/**
 * @file
 * @brief SubSceneNodeScriptファイル
 */

using UnityEngine;
using ToffMonaka.UnityBase.Data;
using ToffMonaka.UnityBase.Scene.VirtualGamePad;
using ToffMonaka.UnityBase.Scene.SideMenu;
using ToffMonaka.UnityBase.Scene.CoverSystem;
using ToffMonaka.UnityBase.Scene.DialogSystem;

namespace ToffMonaka {
namespace UnityBase.Scene {
/**
 * @brief SubSceneNodeScriptCreateDescクラス
 */
public class SubSceneNodeScriptCreateDesc : ToffMonaka.Tml.Scene.SubSceneNodeScriptCreateDesc
{
}

/**
 * @brief SubSceneNodeScriptクラス
 */
public abstract class SubSceneNodeScript : ToffMonaka.Tml.Scene.SubSceneNodeScript
{
    [SerializeField] private GameObject _uiMarginNode = null;
    [SerializeField] private VirtualGamePadNodeScript _virtualGamePadNodeScript = null;
    [SerializeField] private SideMenuNodeScript _sideMenuNodeScript = null;
    [SerializeField] private DialogSystemNodeScript _dialogSystemNodeScript = null;
    [SerializeField] private CoverSystemNodeScript _coverSystemNodeScript = null;

    public new SubSceneNodeScriptCreateDesc createDesc{get; private set;} = null;

    /**
     * @brief _OnGetScriptType関数
     * @return script_type (script_type)
     */
    protected override ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE _OnGetScriptType()
    {
        return ((ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_TYPE)SceneUtil.SCRIPT_TYPE.SUB_SCENE_NODE);
    }

    /**
     * @brief _OnGetScriptNotifyTypeArray関数
     * @return script_notify_type_ary (script_notify_type_array)
     */
    protected override ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE[] _OnGetScriptNotifyTypeArray()
    {
        ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE[] script_notify_type_ary = {
            (ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE)Scene.SceneUtil.SCRIPT_NOTIFY_TYPE.LANGUAGE_TYPE_UPDATE,
            (ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE)Scene.SceneUtil.SCRIPT_NOTIFY_TYPE.UI_MARGIN_UPDATE
        };

        return (script_notify_type_ary);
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

        this._ResetUiMargin();
        this._ResetText();

        // VirtualGamePadNodeScript Create
        if (this._virtualGamePadNodeScript != null) {
            var script = this._virtualGamePadNodeScript;
            var script_create_desc = new VirtualGamePadNodeScriptCreateDesc();

            script.Create(script_create_desc);
            script.Open(0);
        }

        // SideMenuNodeScript Create
        if (this._sideMenuNodeScript != null) {
            var script = this._sideMenuNodeScript;
            var script_create_desc = new SideMenuNodeScriptCreateDesc();

            script.Create(script_create_desc);
            script.Open(0);
        }

        // DialogSystemNodeScript Create
        if (this._dialogSystemNodeScript != null) {
            var script = this._dialogSystemNodeScript;
            var script_create_desc = new DialogSystemNodeScriptCreateDesc();

            script.Create(script_create_desc);
            script.Open(0);
        }

        // CoverSystemNodeScript Create
        if (this._coverSystemNodeScript != null) {
            var script = this._coverSystemNodeScript;
            var script_create_desc = new CoverSystemNodeScriptCreateDesc();

            script.Create(script_create_desc);
            script.Open(0);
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
            this.SetCreateDesc(new SubSceneNodeScriptCreateDesc());

            return;
        }

	    this.createDesc = create_desc as SubSceneNodeScriptCreateDesc;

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
        if (this._coverSystemNodeScript != null) {
            this._coverSystemNodeScript.CloseCover();
        }

        base._OnOpen();

        return;
    }

    /**
     * @brief _OnOpened関数
     */
    protected override void _OnOpened()
    {
        SceneUtil.GetManager().EnableInputEventSystem();

        if (this._coverSystemNodeScript != null) {
            this._coverSystemNodeScript.CloseCover();
        }

        base._OnOpened();

        return;
    }

    /**
     * @brief _OnClose関数
     */
    protected override void _OnClose()
    {
        SceneUtil.GetManager().DisableInputEventSystem();

        if (this._coverSystemNodeScript != null) {
            this._coverSystemNodeScript.CloseCover();
        }

        base._OnClose();

        return;
    }

    /**
     * @brief _OnClosed関数
     */
    protected override void _OnClosed()
    {
        if (this._coverSystemNodeScript != null) {
            this._coverSystemNodeScript.CloseCover();
        }

        base._OnClosed();

        return;
    }

    /**
     * @brief _OnNotifyFromManager関数
     * @param notify_type (notify_type)
     */
    protected override void _OnNotifyFromManager(ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE notify_type)
    {
        base._OnNotifyFromManager(notify_type);

		switch (notify_type) {
		case (ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE)Scene.SceneUtil.SCRIPT_NOTIFY_TYPE.UI_MARGIN_UPDATE: {
            this._ResetUiMargin();

			break;
		}
		case (ToffMonaka.Tml.Scene.SceneUtil.SCRIPT_NOTIFY_TYPE)Scene.SceneUtil.SCRIPT_NOTIFY_TYPE.LANGUAGE_TYPE_UPDATE: {
            this._ResetText();

			break;
		}
		}

        return;
    }

    /**
     * @brief _ResetUiMargin関数
     */
    protected virtual void _ResetUiMargin()
    {
        var rect_transform = this._uiMarginNode.GetComponent<RectTransform>();

        rect_transform.offsetMin = new Vector2(DataUtil.systemConfigFile.data.graphicUiMarginLeft, DataUtil.systemConfigFile.data.graphicUiMarginBottom);
        rect_transform.offsetMax = new Vector2(-DataUtil.systemConfigFile.data.graphicUiMarginRight, -DataUtil.systemConfigFile.data.graphicUiMarginTop);

        return;
    }

    /**
     * @brief _ResetText関数
     */
    protected virtual void _ResetText()
    {
        return;
    }

    /**
     * @brief GetVirtualGamePadNodeScript関数
     * @return virtual_game_pad_node_script (virtual_game_pad_node_script)
     */
    public VirtualGamePadNodeScript GetVirtualGamePadNodeScript()
    {
        return (this._virtualGamePadNodeScript);
    }

    /**
     * @brief GetSideMenuNodeScript関数
     * @return side_menu_node_script (side_menu_node_script)
     */
    public SideMenuNodeScript GetSideMenuNodeScript()
    {
        return (this._sideMenuNodeScript);
    }

    /**
     * @brief GetDialogSystemNodeScript関数
     * @return dialog_sys_node_script (dialog_system_node_script)
     */
    public DialogSystemNodeScript GetDialogSystemNodeScript()
    {
        return (this._dialogSystemNodeScript);
    }

    /**
     * @brief GetCoverSystemNodeScript関数
     * @return cover_sys_node_script (cover_system_node_script)
     */
    public CoverSystemNodeScript GetCoverSystemNodeScript()
    {
        return (this._coverSystemNodeScript);
    }
}
}
}
