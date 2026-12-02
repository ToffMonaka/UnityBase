/**
 * @file
 * @brief CheatStageBoardNodeScriptファイル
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
 * @brief CheatStageBoardNodeScriptCreateDescクラス
 */
public class CheatStageBoardNodeScriptCreateDesc : StageBoardNodeScriptCreateDesc
{
}

/**
 * @brief CheatStageBoardNodeScriptクラス
 */
public class CheatStageBoardNodeScript : StageBoardNodeScript
{
    [SerializeField] private TMP_Text _commandNameText = null;
    [SerializeField] private TMP_Text _commandResultText = null;
    [SerializeField] private TMP_InputField _commandInputField = null;
    [SerializeField] private ScrollRect _scrollRect = null;
    [SerializeField] private CheatStageBoardItemNodeScript _itemNodeScript = null;
    [SerializeField] private TMP_Text _okButtonNameText = null;
    [SerializeField] private TMP_Text _cancelButtonNameText = null;

    public new CheatStageBoardNodeScriptCreateDesc createDesc{get; private set;} = null;

    private CheatCommand _cheatCommand = new();
    private CheatCommandCalculateOption _cheatCommandCalculateOption = new();
    private double _calculateValue = 0.0;
    private int _calculateResultValue = 0;
    private List<CheatStageBoardItemNodeScript> _itemNodeScriptContainer = new();

    /**
     * @brief _OnGetScriptType関数
     * @return script_type (script_type)
     */
    protected override ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE _OnGetScriptType()
    {
        return ((ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE)SceneUtil.SCRIPT_TYPE.SIDE_MENU_CHEAT_STAGE_BOARD_NODE);
    }

    /**
     * @brief _OnGetBoardType関数
     * @return board_type (board_type)
     */
    protected override SceneUtil.SIDE_MENU_BOARD_TYPE _OnGetBoardType()
    {
        return (SceneUtil.SIDE_MENU_BOARD_TYPE.CHEAT_STAGE);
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
        return (SceneUtil.SIDE_MENU_STAGE_BOARD_TYPE.CHEAT);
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

        this._itemNodeScript.gameObject.SetActive(false);

        {// ItemNodeScript Create
            CheatCommandUtil.ADD_CODE_TYPE[] add_code_type_ary = {
                CheatCommandUtil.ADD_CODE_TYPE.FUNCTION_DELETE_DATA
            };

            foreach (var add_code_type in add_code_type_ary) {
                var script = GameObject.Instantiate(this._itemNodeScript.gameObject, this._itemNodeScript.gameObject.transform.parent).GetComponent<CheatStageBoardItemNodeScript>();
                var script_create_desc = new CheatStageBoardItemNodeScriptCreateDesc();

                script_create_desc.addCodeType = add_code_type;
                script_create_desc.onClick = (owner) =>
                {
                    if (this._cheatCommand.GetCode().Length <= 0) {
                        this.SetCheatCommand(CheatCommandUtil.ADD_CODE_NAME_ARRAY[(int)owner.GetAddCodeType()] + CheatCommandUtil.ADD_CODE_PARAMETER_ARRAY[(int)owner.GetAddCodeType()] + ";");
                    } else {
                        this.SetCheatCommand(this._cheatCommand.GetCode() + " " + CheatCommandUtil.ADD_CODE_NAME_ARRAY[(int)owner.GetAddCodeType()] + CheatCommandUtil.ADD_CODE_PARAMETER_ARRAY[(int)owner.GetAddCodeType()] + ";");
                    }

                    return;
                };

                script.Create(script_create_desc);
                script.Open(0);

                this._itemNodeScriptContainer.Add(script);
            }
        }

        this.SetCheatCommand(this._cheatCommand.GetCode());

        return (0);
    }

    /**
     * @brief SetCreateDesc関数
     * @param create_desc (create_desc)
     */
    public override void SetCreateDesc(ToffMonaka.Tml.Scene.ScriptCreateDesc create_desc = null)
    {
        if (create_desc == null) {
            this.SetCreateDesc(new CheatStageBoardNodeScriptCreateDesc());

            return;
        }

	    this.createDesc = create_desc as CheatStageBoardNodeScriptCreateDesc;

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

        this.SetCheatCommand("");
        this._cheatCommandCalculateOption.Init();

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

        this._nameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.CHEAT));

        this._commandNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.COMMAND));

        this._okButtonNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.OK));
        this._cancelButtonNameText.SetText(DataUtil.GetText(DataUtil.MST_TEXT_ID.CANCEL));

        return;
    }

    /**
     * @brief OnCommandInputFieldEndEdit関数
     * @param event_val (event_value)
     */
    public void OnCommandInputFieldEndEdit(string event_val)
    {
        this.SetCheatCommand(this._commandInputField.text);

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

        this._cheatCommand.Calculate(out this._calculateValue, this._cheatCommandCalculateOption, false);

        this._onCloseStageBoard(this);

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
     * @brief GetCheatCommand関数
     * @return cheat_cmd (cheat_command)
     */
    public CheatCommand GetCheatCommand()
    {
        return (this._cheatCommand);
    }

    /**
     * @brief SetCheatCommand関数
     * @param code (code)
     */
    public void SetCheatCommand(string code)
    {
        this._cheatCommand.SetCode(code);

        this._commandInputField.SetTextWithoutNotify(this._cheatCommand.GetCode());

        this._calculateResultValue = this._cheatCommand.Calculate(out this._calculateValue, this._cheatCommandCalculateOption, true);

        if (this._calculateResultValue < 0) {
            this._commandResultText.SetText("BAD");
            this._commandResultText.color = new UnityEngine.Color(252.0f / 255.0f, 8.0f / 255.0f, 8.0f / 255.0f, 1.0f);

            return;
        }

        this._commandResultText.SetText("GOOD");
        this._commandResultText.color = new UnityEngine.Color(8.0f / 255.0f, 252.0f / 255.0f, 8.0f / 255.0f, 1.0f);

        return;
    }
}
}
}
