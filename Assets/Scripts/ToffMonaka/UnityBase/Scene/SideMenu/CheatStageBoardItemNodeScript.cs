/**
 * @file
 * @brief CheatStageBoardItemNodeScriptファイル
 */

using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

namespace ToffMonaka {
namespace UnityBase.Scene.SideMenu {
/**
 * @brief CheatStageBoardItemNodeScriptCreateDescクラス
 */
public class CheatStageBoardItemNodeScriptCreateDesc : ToffMonaka.Tml.Scene.NodeScriptCreateDesc
{
    public CheatCommandUtil.ADD_CODE_TYPE addCodeType = CheatCommandUtil.ADD_CODE_TYPE.NONE;
    public System.Action<CheatStageBoardItemNodeScript> onClick = null;
}

/**
 * @brief CheatStageBoardItemNodeScriptクラス
 */
public class CheatStageBoardItemNodeScript : ToffMonaka.Tml.Scene.NodeScript
{
    [SerializeField] private TMP_Text _nameText = null;
    [SerializeField] private TMP_Text _parameterText = null;

    public new CheatStageBoardItemNodeScriptCreateDesc createDesc{get; private set;} = null;

    private CheatCommandUtil.ADD_CODE_TYPE _addCodeType = CheatCommandUtil.ADD_CODE_TYPE.NONE;
    private System.Action<CheatStageBoardItemNodeScript> _onClick = null;

    /**
     * @brief _OnGetScriptType関数
     * @return script_type (script_type)
     */
    protected override ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE _OnGetScriptType()
    {
        return ((ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE)SceneUtil.SCRIPT_TYPE.SIDE_MENU_CHEAT_STAGE_BOARD_ITEM_NODE);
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

        this._addCodeType = this.createDesc.addCodeType;
        this._onClick = this.createDesc.onClick;

        this._nameText.SetText(CheatCommandUtil.ADD_CODE_NAME_ARRAY[(int)this._addCodeType]);
        this._parameterText.SetText(CheatCommandUtil.ADD_CODE_PARAMETER_ARRAY[(int)this._addCodeType]);

        return (0);
    }

    /**
     * @brief SetCreateDesc関数
     * @param create_desc (create_desc)
     */
    public override void SetCreateDesc(ToffMonaka.Tml.Scene.ScriptCreateDesc create_desc = null)
    {
        if (create_desc == null) {
            this.SetCreateDesc(new CheatStageBoardItemNodeScriptCreateDesc());

            return;
        }

	    this.createDesc = create_desc as CheatStageBoardItemNodeScriptCreateDesc;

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
     * @brief OnPointerClick関数
     * @param event_dat (event_data)
     */
    public void OnPointerClick(PointerEventData event_dat)
    {
        if (!this.IsControllable()) {
            return;
        }

        SceneUtil.GetManager().PlaySoundSe((int)SceneUtil.SOUND_SE_INDEX.OK2);

        this._onClick?.Invoke(this);

        return;
    }

    /**
     * @brief GetAddCodeType関数
     * @return add_code_type (add_code_type)
     */
    public CheatCommandUtil.ADD_CODE_TYPE GetAddCodeType()
    {
        return (this._addCodeType);
    }
}
}
}
