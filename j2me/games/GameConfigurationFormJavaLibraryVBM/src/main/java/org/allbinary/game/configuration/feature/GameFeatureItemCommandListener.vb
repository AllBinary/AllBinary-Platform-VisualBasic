' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class GameFeatureItemCommandListener
        Implements ItemCommandListener
        Public f_logUtil As LogUtil
        Public f_gameOptionsForm As GameOptionsForm

        Private Sub jfields_GameFeatureItemCommandListener()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal gameOptionsForm_ As GameOptionsForm)
            Me.jfields_GameFeatureItemCommandListener()
        Me.f_gameOptionsForm = gameOptionsForm_
        End Sub
    

        Public Overridable Overloads Sub commandAction(ByVal command_ As Command, ByVal item As LcduiItem)
        Try
            Dim itemLabel As String = item.getLabel()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_ITEM_LABEL).append(itemLabel)), Me, MidletStrings.getInstance().f_COMMAND_ACTION)
            If TypeOf item Is GameConfigurationGauge Then
                GameConfigurationUtil.getInstance().change(Me.f_gameOptionsForm, CType(item, GameConfigurationGauge))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, MidletStrings.getInstance().f_COMMAND_ACTION, e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_ItemCommandListener_commandAction_1(ByVal jp0 As Command, ByVal jp1 As LcduiItem) Implements ItemCommandListener.commandAction
            Me.commandAction(jp0, jp1)
        End Sub
    End Class

End Namespace

