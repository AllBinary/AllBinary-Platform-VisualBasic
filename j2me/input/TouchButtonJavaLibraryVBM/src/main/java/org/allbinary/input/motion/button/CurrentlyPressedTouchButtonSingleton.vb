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

    Public Class CurrentlyPressedTouchButtonSingleton
        Public f_list As BasicArrayList
        Public Shared f_instance As CurrentlyPressedTouchButtonSingleton

        Shared Sub New()
            CurrentlyPressedTouchButtonSingleton.f_instance = New CurrentlyPressedTouchButtonSingleton()
        End Sub

        Private Sub jfields_CurrentlyPressedTouchButtonSingleton()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As CurrentlyPressedTouchButtonSingleton
        Return CurrentlyPressedTouchButtonSingleton.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CurrentlyPressedTouchButtonSingleton()
        End Sub
    

        Public Overridable Overloads Function size() As Integer
        Return Me.f_list.size()
        End Function
    

        Public Overridable Overloads Function removeAt(ByVal index As Integer) As TouchButtonInput
        Return CType(Me.f_list.removeAt(index), TouchButtonInput)
        End Function
    

        Public Overridable Overloads Function remove(ByVal touchButtonInput_ As TouchButtonInput) As Boolean
        Return Me.f_list.remove(touchButtonInput_)
        End Function
    

        Public Overridable Overloads Function [get](ByVal index As Integer) As TouchButtonInput
        Return CType(Me.f_list.f_objectArray(index), TouchButtonInput)
        End Function
    

        Public Overridable Overloads Function contains(ByVal touchButtonInput_ As TouchButtonInput) As Boolean
        Return Me.f_list.contains(touchButtonInput_)
        End Function
    

        Public Overridable Overloads Sub add(ByVal touchButtonInput_ As TouchButtonInput)
        Me.f_list.add(touchButtonInput_)
        End Sub
    End Class

End Namespace

