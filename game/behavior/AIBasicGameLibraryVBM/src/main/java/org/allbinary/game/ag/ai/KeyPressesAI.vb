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

    Public Class KeyPressesAI
        Inherits BasicAI
        Public f_on As Boolean
        Public f_keys As Object()

        Private Sub jfields_KeyPressesAI()
            Me.f_on = True
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_KeyPressesAI()
        
        Me.f_keys = New Object((hashtable_.size()) - 1) {}
        Dim objectArray As Object() = HashtableUtil.getInstance().getKeysAsArray(hashtable_)
        Dim size As Integer = objectArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_keys(index) = CObj(hashtable_.[get](CObj(objectArray(index))))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_on Then
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_keys.Length
                MyBase.processKeyAI(Me.f_keys(index).intValue())
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        End If
        End Sub
    

        Public Overridable Overloads Sub toggle()
        If Me.isOn() Then
            Me.setOn(False)
        Else
            Me.setOn(True)
        End If
        End Sub
    

        Public Overridable Overloads Sub disable()
        Me.setOn(False)
        End Sub
    

        Public Overridable Overloads Sub enable()
        Me.setOn(True)
        End Sub
    

        Public Overloads Sub setOn(ByVal [on] As Boolean)
        Me.f_on = [on]
        End Sub
    

        Public Overridable Overloads Function isOn() As Boolean
        Return Me.f_on
        End Function
    End Class

End Namespace

