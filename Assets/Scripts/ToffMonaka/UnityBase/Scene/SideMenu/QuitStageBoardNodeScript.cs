/**
 * @file
 * @brief QuitStageBoardNodeScriptファイル
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using ToffMonaka.UnityBase.Data;
using ToffMonaka.UnityBase.Scene.TitleSubScene;

namespace ToffMonaka {
namespace UnityBase.Scene.SideMenu {
/**
 * @brief QuitStageBoardNodeScriptCreateDescクラス
 */
public class QuitStageBoardNodeScriptCreateDesc : StageBoardNodeScriptCreateDesc
{
}

/**
 * @brief QuitStageBoardNodeScriptクラス
 */
public class QuitStageBoardNodeScript : StageBoardNodeScript
{
    [SerializeField] private ScrollRect _scrollRect = null;
    [SerializeField] private TMP_Text _backToTitleNameText = null;
    [SerializeField] private Toggle _backToTitleToggle = null;
    [SerializeField] private TMP_Text _quitNameText = null;
    [SerializeField] private Toggle _quitToggle = null;
    [SerializeField] private TMP_Text _okButtonNameText = null;
    [SerializeField] private TMP_Text _cancelButtonNameText = null;

    public new QuitStageBoardNodeScriptCreateDesc createDesc{get; private set;} = null;

    /**
     * @brief _OnGetScriptType関数
     * @return script_type (script_type)
     */
    protected override ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE _OnGetScriptType()
    {
        return ((ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE)SceneUtil.SCRIPT_TYPE.SIDE_MENU_QUIT_STAGE_BOARD_NODE);
    }

    /**
     * @brief _OnGetBoardType関数
     * @return board_type (board_type)
     */
    protected override SceneUtil.SIDE_MENU_BOARD_TYPE _OnGetBoardType()
    {
        return (SceneUtil.SIDE_MENU_BOARD_TYPE.QUIT_STAGE);
    }

    /**
     * @brief _OnGetSelect2BoardType関数
     * @return select2_board_type (select2_board_type)
     */
    protected override SceneUtil.SIDE_MENU_SELECT2_BOARD_TYPE _OnGetSelect2BoardType()
    {
        return (SceneUtil.SIDE_MENU_SELECT2_BOARD_TYPE.NONE);
    }

    /**
     * @brief _OnGetStageBoardType関数
     * @return stage_board_type (stage_board_type)
     */
    protected override SceneUtil.SIDE_MENU_STAGE_BOARD_TYPE _OnGetStageBoardType()
    {
        return (SceneUtil.SIDE_MENU_STAGE_BOARD_TYPE.QUIT);
    }

    /**
     * @brief _OnAwake関数
     */
    protected override void _OnAwake()
    {
        base._OnAwake();

        return;
    }

    /**
     * @brief _OnDestroy関数
     */
    protected override void _OnDestroy()
    {
        base._OnDestroy();

        return;
    }

    /**
     * @brief _OnCreate関数
     * @return result_val (result_value)<br>
     * 0未満=失敗
     */
    protected override int _OnCreate()
    {
        if (base._OnCreate() < 0) {
            return (-1);
        }

        return (0);
    }

    /**
     * @brief SetCreateDesc関数
     * @param create_desc (create_desc)
     */
    public override void SetCreateDesc(ToffMonaka.Tml.Scene.ScriptCreateDesc create_desc = null)
    {
        if (create_desc == null) {
            this.SetCreateDesc(new QuitStageBoardNodeScriptCreateDesc());

            return;
        }

	    this.createDesc = create_desc as QuitStageBoardNodeScriptCreateDesc;

        base.SetCreateDesc(this.createDesc);

        return;
    }

    /**
     * @brief _OnUpdate関数
     */
    protected override void _OnUpdate()
    {
        base._OnUpdate();

        return;
    }

    /**
     * @brief _OnOpen関数
     */
    protected override void _OnOpen()
    {
        base._OnOpen();

        this._scrollRect.verticalNormalizedPosition = 1.0f;

        this._backToTitleToggle.SetIsOnWithoutNotify(false);
        this._quitToggle.SetIsOnWithoutNotify(false);

        return;
    }

    /**
     * @brief _OnClose関数
     */
    protected override void _OnClose()
    {
        base._OnClose();

        return;
    }

    /**
     * @brief _ResetText関数
     */
    protected override void _ResetText()
    {
        base._ResetText();

        this._nameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.QUIT));

        this._backToTitleNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.BACK_TO_TITLE));
        this._quitNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.QUIT));

        this._okButtonNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.OK));
        this._cancelButtonNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.CANCEL));

        return;
    }

    /**
     * @brief OnBackToTitleToggleValueChanged関数
     * @param event_val (event_value)
     */
    public void OnBackToTitleToggleValueChanged(bool event_val)
    {
        if (this._backToTitleToggle.isOn) {
            this._quitToggle.SetIsOnWithoutNotify(false);
        }

        if (!this.IsControllable()) {
            return;
        }

        if (this._backToTitleToggle.isOn) {
            SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.OK2);
        } else {
            SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.CANCEL);
        }

        return;
    }

    /**
     * @brief OnQuitToggleValueChanged関数
     * @param event_val (event_value)
     */
    public void OnQuitToggleValueChanged(bool event_val)
    {
        if (this._quitToggle.isOn) {
            this._backToTitleToggle.SetIsOnWithoutNotify(false);
        }

        if (!this.IsControllable()) {
            return;
        }

        if (this._quitToggle.isOn) {
            SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.OK2);
        } else {
            SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.CANCEL);
        }

        return;
    }

    /**
     * @brief OnOkButtonPointerClick関数
     * @param event_dat (event_data)
     */
    public void OnOkButtonPointerClick(PointerEventData event_dat)
    {
        if (!this.IsControllable()) {
            return;
        }

        SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.OK2);

        if (this._backToTitleToggle.isOn) {
            SceneUtil.GetManager().GetSubSceneNodeScript().Close(1, (owner) =>
            {
                {// TitleSubSceneNodeScript Create
                    var script = SceneUtil.GetManager().ChangeSubScene(Util.FILE_PATH.TITLE_SUB_SCENE_PREFAB) as TitleSubSceneNodeScript;
                    var script_create_desc = new TitleSubSceneNodeScriptCreateDesc();

                    script.Create(script_create_desc);
                    script.Open(1);
                }

                return;
            });
        } else if (this._quitToggle.isOn) {
            SceneUtil.GetManager().EndMainScene();
        } else {
            this._onCloseStageBoard(this);
        }

        return;
    }

    /**
     * @brief OnCancelButtonPointerClick関数
     * @param event_dat (event_data)
     */
    public void OnCancelButtonPointerClick(PointerEventData event_dat)
    {
        if (!this.IsControllable()) {
            return;
        }

        SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.CANCEL);

        this._onCloseStageBoard(this);

        return;
    }
}
}
}
