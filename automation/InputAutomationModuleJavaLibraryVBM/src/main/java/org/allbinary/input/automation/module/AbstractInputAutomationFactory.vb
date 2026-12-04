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

    Public Class AbstractInputAutomationFactory
        Inherits InputAutomationModuleFactoryInterface
        Public f_name As String
        Public f_jPanel As JPanel
        Public f_helpSet As HelpSet
    

        Public Sub New(ByVal name As String, ByVal jPanel As JPanel, ByVal helpSet As HelpSet)
        Me.f_name = name
        Me.f_jPanel = jPanel
        Me.f_helpSet = helpSet
        End Sub
    

        Public Sub New(ByVal name As String, ByVal jPanel As JPanel)
        Me.f_name = name
        Me.f_jPanel = jPanel
        Dim url_ As URL = JR.getClass(Me).getResource("/help/Help.hs")
        Me.f_helpSet = JavaHelpUtil.getInstance().getHelpSet(url_)
        End Sub
    

        Public Overloads Overrides Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overloads Overrides Function getConfigurationJPanel() As JPanel
        Return Me.f_jPanel
        End Function
    

        Public Overloads Overrides Function getHelpSet() As HelpSet
        Return Me.f_helpSet
        End Function
    End Class

End Namespace

