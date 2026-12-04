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

    Public Class GameConfigurationTextInput
        Public f_label As String
        Public f_text As String
        Public Shared f_hashtable As ABHashtable
        Public Shared f_SIMULATOR_IP As GameConfigurationTextInput
        Public Shared f_SIMULATOR_PORT As GameConfigurationTextInput

        Shared Sub New()
            GameConfigurationTextInput.f_hashtable = StdUtil.getInstance().createHashtable()
            GameConfigurationTextInput.f_SIMULATOR_IP = New GameConfigurationTextInput("IP: ", "192.168.1.3")
            GameConfigurationTextInput.f_SIMULATOR_PORT = New GameConfigurationTextInput("Port: ", "8010")
        End Sub

        Private Sub jfields_GameConfigurationTextInput()
            Me.f_label = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_text = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal label As String, ByVal text As String)
            Me.jfields_GameConfigurationTextInput()
        Me.setText(text)
        Me.setLabel(label)
        GameConfigurationTextInput.f_hashtable.put(Me.getLabel(), Me)
        End Sub
    

        Public Shared Overloads Sub update(ByVal textField_ As TextField)
        Dim anyType As Object = CObj(textField_.getLabel())
        Dim gameConfigurationTextInput_ As GameConfigurationTextInput = CType(GameConfigurationTextInput.f_hashtable.[get](anyType), GameConfigurationTextInput)
        gameConfigurationTextInput_.setText(textField_.getString())
        End Sub
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        Me.f_text = text
        End Sub
    

        Public Overridable Overloads Function getText() As String
        Return Me.f_text
        End Function
    

        Public Overridable Overloads Sub setLabel(ByVal label As String)
        Me.f_label = label
        End Sub
    

        Public Overridable Overloads Function getLabel() As String
        Return Me.f_label
        End Function
    

        Public Shared Overloads Function getHashtable() As ABHashtable
        Return GameConfigurationTextInput.f_hashtable
        End Function
    End Class

End Namespace

