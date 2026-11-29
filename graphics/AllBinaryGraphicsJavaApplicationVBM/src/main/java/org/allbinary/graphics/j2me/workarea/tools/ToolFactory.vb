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

    Public Class ToolFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_selectedTool As GraphicsItemInterfaceFactoryInterface
        Public f_tool As String
        Public f_SELECTED_LABEL As String
        Public Shared f_instance As ToolFactory

        Shared Sub New()
            ToolFactory.f_instance = New ToolFactory()
        End Sub

        Public Sub New()
            Me.jfields_ToolFactory()
        End Sub

        Private Sub jfields_ToolFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_selectedTool = Nothing
            Me.f_tool = Nothing
            Me.f_SELECTED_LABEL = "Selected: "
        End Sub
    

        Public Shared Overloads Function getInstance() As ToolFactory
        Return ToolFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub setSelectedTool(ByVal tool As String)
        Try
            StatusFactory.getInstance().setStatus(JR.str(Me.f_SELECTED_LABEL) & JR.str(tool))
            Me.f_tool = tool
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setSelectionTool", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getSelectedToolFactory() As GraphicsItemInterfaceFactoryInterface
        StatusFactory.getInstance().setStatus("Tool In Use: " & JR.str(Me.f_tool))
        If Me.f_tool IsNot Nothing Then
            Me.f_selectedTool = GraphicItemFactory.getInstance().getInstance(Me.f_tool)
            Me.f_logUtil.putF("New Tool: " & JR.str(Me.f_selectedTool), Me, "getSelectedToolFactory")
            Return Me.f_selectedTool
        Else
            Return Nothing
        End If
        End Function
    End Class

End Namespace

