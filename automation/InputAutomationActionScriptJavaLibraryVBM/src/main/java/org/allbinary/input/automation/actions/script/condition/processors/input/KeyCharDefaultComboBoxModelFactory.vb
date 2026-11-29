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

    Public Class KeyCharDefaultComboBoxModelFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DefaultComboBoxModel
        Dim defaultComboBoxModel As DefaultComboBoxModel = New DefaultComboBoxModel()
        Dim keyArray As Object() = KeySingletonFactory.getArray()
        If True Then
        Dim index As Integer = 0
        Do While index < keyArray.Length
            Dim nextKey As Object = keyArray(index)
            Dim keyStroke As KeyStroke = KeyStroke.getKeyStroke(JR.intValue(nextKey), 0)
            Dim keyChar As Char = KeyStrokeMap.getChar(keyStroke)
            defaultComboBoxModel.addElement(JCharacter.toString(keyChar))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return defaultComboBoxModel
        End Function
    End Class

End Namespace

