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

    Public Class JavaHelpUtil
        Public f_logUtil As LogUtil
        Public f_point As Point
        Public f_dimension As Dimension
        Public f_contextSensitiveHelpActionEvent As ActionEvent
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As JavaHelpUtil

        Shared Sub New()
            JavaHelpUtil.f_instance = New JavaHelpUtil()
        End Sub

        Private Sub jfields_JavaHelpUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_point = New Point(0, 0)
            Me.f_dimension = New Dimension(640, 480)
            Me.f_contextSensitiveHelpActionEvent = New ActionEvent(New JLabel(), ActionEvent.f_ACTION_FIRST, Nothing)
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As JavaHelpUtil
        Return JavaHelpUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_JavaHelpUtil()
        End Sub
    

        Public Overridable Overloads Function getHelpSet(ByVal filePath As String) As HelpSet
        Try
            Dim helpSetURI As URI = New File(filePath).toURI()
            Dim helpSetURL As URL = helpSetURI.toURL()
            Return Me.getHelpSet(helpSetURL)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, JavaHelpUtil.getInstance(), "set", e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getHelpSet(ByVal url_ As URL) As HelpSet
        Try
            Return New HelpSet(Nothing, url_)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, JavaHelpUtil.getInstance(), "set", e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub show(ByVal helpSet As HelpSet)
        Try
            Dim helpBroker As HelpBroker = helpSet.createHelpBroker()
            helpBroker.setLocation(Me.f_point)
            helpBroker.setSize(Me.f_dimension)
            Call New DisplayHelpFromSource(helpBroker).actionPerformed(Me.f_contextSensitiveHelpActionEvent)
            Me.f_logUtil.putF("CSH Action", JavaHelpUtil.getInstance(), "show")
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, JavaHelpUtil.getInstance(), "show", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        Try
            Dim javaHelpUtil_ As JavaHelpUtil = JavaHelpUtil.getInstance()
            javaHelpUtil_.show(javaHelpUtil_.getHelpSet("G:/mnt/bc/mydev/working/automation/InputAutomationJavaApplication/AllBinaryInputAutomationHelp/AllBinaryInputAutomation.hs"))
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

