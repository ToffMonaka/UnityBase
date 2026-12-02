/**
 * @file
 * @brief InfoPrivacyPolicyStageBoardNodeScriptファイル
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using ToffMonaka.UnityBase.Data;

namespace ToffMonaka {
namespace UnityBase.Scene.SideMenu {
/**
 * @brief InfoPrivacyPolicyStageBoardNodeScriptCreateDescクラス
 */
public class InfoPrivacyPolicyStageBoardNodeScriptCreateDesc : StageBoardNodeScriptCreateDesc
{
}

/**
 * @brief InfoPrivacyPolicyStageBoardNodeScriptクラス
 */
public class InfoPrivacyPolicyStageBoardNodeScript : StageBoardNodeScript
{
    [SerializeField] private ScrollRect _scrollRect = null;
    [SerializeField] private float _scrollBarMinSize = 64.0f;
    [SerializeField] private GameObject _messageNode = null;
    [SerializeField] private TMP_Text _cancelButtonNameText = null;

    public new InfoPrivacyPolicyStageBoardNodeScriptCreateDesc createDesc{get; private set;} = null;

    private List<GameObject> _messageNodeContainer = new();

    /**
     * @brief _OnGetScriptType関数
     * @return script_type (script_type)
     */
    protected override ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE _OnGetScriptType()
    {
        return ((ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE)SceneUtil.SCRIPT_TYPE.SIDE_MENU_INFO_PRIVACY_POLICY_STAGE_BOARD_NODE);
    }

    /**
     * @brief _OnGetBoardType関数
     * @return board_type (board_type)
     */
    protected override SceneUtil.SIDE_MENU_BOARD_TYPE _OnGetBoardType()
    {
        return (SceneUtil.SIDE_MENU_BOARD_TYPE.INFO_PRIVACY_POLICY_STAGE);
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
        return (SceneUtil.SIDE_MENU_STAGE_BOARD_TYPE.INFO_PRIVACY_POLICY);
    }

    /**
     * @brief _OnAwake関数
     */
    protected override void _OnAwake()
    {
        base._OnAwake();

        this._messageNode.SetActive(false);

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
            this.SetCreateDesc(new InfoPrivacyPolicyStageBoardNodeScriptCreateDesc());

            return;
        }

	    this.createDesc = create_desc as InfoPrivacyPolicyStageBoardNodeScriptCreateDesc;

        base.SetCreateDesc(this.createDesc);

        return;
    }

    /**
     * @brief _OnUpdate関数
     */
    protected override void _OnUpdate()
    {
        base._OnUpdate();

        this._UpdateScrollBarSize();

        return;
    }

    /**
     * @brief _OnOpen関数
     */
    protected override void _OnOpen()
    {
        base._OnOpen();

        this._scrollRect.verticalNormalizedPosition = 1.0f;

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

        this._nameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.INFO) + " > " + DataUtil.GetText(DataUtil.MST_TEXT_ID.PRIVACY_POLICY));

        this._cancelButtonNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.CANCEL));

        {// MessageNode Create
            string[] txt_ary;

		    switch (DataUtil.systemConfigFile.data.systemLanguageType) {
		    case Util.LANGUAGE_TYPE.JAPANESE: {
                txt_ary = PrivacyPolicyMessageUtil.JAPANESE_TEXT_ARRAY;

			    break;
		    }
		    default: {
                txt_ary = PrivacyPolicyMessageUtil.ENGLISH_TEXT_ARRAY;

			    break;
		    }
		    }

            foreach (var node in this._messageNodeContainer) {
                node.SetActive(false);

                GameObject.Destroy(node);
            }

            this._messageNodeContainer.Clear();

            for (int txt_i = 0; txt_i < txt_ary.Length; ++txt_i) {
                var txt = (txt_i <= 0) ? txt_ary[txt_i] : "\n" + txt_ary[txt_i];
                var node = GameObject.Instantiate(this._messageNode, this._messageNode.transform.parent);

                node.SetActive(true);
                node.GetComponent<TMP_Text>().SetText(txt);

                this._messageNodeContainer.Add(node);
            }
        }

        return;
    }

    /**
     * @brief OnScrollRectValueChanged関数
     * @param event_pos (event_position)
     */
    public void OnScrollRectValueChanged(Vector2 event_pos)
    {
        this._UpdateScrollBarSize();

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

    /**
     * @brief _UpdateScrollBarSize関数
     */
    private void _UpdateScrollBarSize()
    {
        if (this._scrollRect.vertical) {
            if (this._scrollRect.verticalScrollbar != null) {
                var min_size = 1.0f / this._scrollRect.viewport.rect.height * this._scrollBarMinSize;

                if (this._scrollRect.verticalScrollbar.size < min_size) {
                    this._scrollRect.verticalScrollbar.size = min_size;
                }
            }
        }

        return;
    }
}
}
}
