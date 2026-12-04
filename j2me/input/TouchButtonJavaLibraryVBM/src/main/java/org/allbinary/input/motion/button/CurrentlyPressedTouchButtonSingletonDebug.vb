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

    Public Class CurrentlyPressedTouchButtonSingletonDebug
        Inherits CurrentlyPressedTouchButtonSingleton
        Public f_string As String
        Public f_listString As String
        Public f_appendText As String
        Public f_PRESSED_AND_FIRED As String
        Public f_PRESSED_AND_NOT_FIRED As String
        Public f_ASSOCIATED_RELEASED_AND_FIRED As String
        Public f_RELEASED_AND_FIRED As String
        Public f_RELEASED_AND_FIRED_2 As String
        Public f_RELEASED_AND_NOT_FIRED As String
        Public Shared f_instanceC As CurrentlyPressedTouchButtonSingletonDebug

        Shared Sub New()
            CurrentlyPressedTouchButtonSingletonDebug.f_instanceC = New CurrentlyPressedTouchButtonSingletonDebug()
        End Sub

        Public Sub New()
            Me.jfields_CurrentlyPressedTouchButtonSingletonDebug()
        End Sub

        Private Sub jfields_CurrentlyPressedTouchButtonSingletonDebug()
            Me.f_string = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_listString = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_appendText = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_PRESSED_AND_FIRED = "pressed & fired"
            Me.f_PRESSED_AND_NOT_FIRED = "pressed in button but not fired"
            Me.f_ASSOCIATED_RELEASED_AND_FIRED = "assoc. rel & fired"
            Me.f_RELEASED_AND_FIRED = "rel & fired 1"
            Me.f_RELEASED_AND_FIRED_2 = "rel & fired 2"
            Me.f_RELEASED_AND_NOT_FIRED = "rel & not fired"
        End Sub
    

        Public Shared Overloads Function getInstance() As CurrentlyPressedTouchButtonSingleton
        Return CurrentlyPressedTouchButtonSingletonDebug.f_instanceC
        End Function
    

        Public Overloads Sub appendTouchButtonInput(ByVal append As String, ByVal touchButtonInput_ As TouchButtonInput)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.toString(touchButtonInput_))
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(append)
        Me.f_appendText = JR.toString(stringBuffer)
        Me.f_string = JR.toString(New StringMaker().append(Me.f_listString).append(Me.f_appendText))
        End Sub
    

        Public Overloads Sub append(ByVal append_ As String)
        Me.f_appendText = JR.toString(New StringMaker().append(Me.f_appendText).append(append_))
        Me.f_string = JR.toString(New StringMaker().append(Me.f_listString).append(Me.f_appendText))
        End Sub
    

        Public Overridable Overloads Sub clearLog(ByVal x As Integer, ByVal y As Integer)
        Me.f_appendText = JR.toString(New StringMaker().append(GPoint.toStringStatic(x, y, 0)).append(CommonSeps.getInstance().f_SPACE))
        Me.f_string = JR.toString(New StringMaker().append(Me.f_listString).append(Me.f_appendText))
        End Sub
    

        Public Overridable Overloads Sub releaseAndNotFired()
        Me.append(Me.f_RELEASED_AND_NOT_FIRED)
        End Sub
    

        Public Overridable Overloads Sub releaseAndFired(ByVal touchButtonInput_ As TouchButtonInput)
        Me.appendTouchButtonInput(Me.f_RELEASED_AND_FIRED, touchButtonInput_)
        End Sub
    

        Public Overridable Overloads Sub releaseAndFired2(ByVal touchButtonInput_ As TouchButtonInput)
        Me.appendTouchButtonInput(Me.f_RELEASED_AND_FIRED_2, touchButtonInput_)
        End Sub
    

        Public Overridable Overloads Sub releaseAndFiredAssociated(ByVal touchButtonInput_ As TouchButtonInput)
        Me.appendTouchButtonInput(Me.f_ASSOCIATED_RELEASED_AND_FIRED, touchButtonInput_)
        End Sub
    

        Public Overridable Overloads Sub pressedAndFired(ByVal touchButtonInput_ As TouchButtonInput)
        Me.appendTouchButtonInput(Me.f_PRESSED_AND_FIRED, touchButtonInput_)
        End Sub
    

        Public Overridable Overloads Sub pressedAndNotFired(ByVal touchButtonInput_ As TouchButtonInput)
        Me.appendTouchButtonInput(Me.f_PRESSED_AND_NOT_FIRED, touchButtonInput_)
        End Sub
    

        Public Overloads Overrides Function removeAt(ByVal index As Integer) As TouchButtonInput
        Dim touchButtonInput_ As TouchButtonInput = MyBase.removeAt(index)
        Me.f_listString = JR.toString(Me.f_list)
        Me.f_string = JR.toString(New StringMaker().append(Me.f_listString).append(Me.f_appendText))
        Return touchButtonInput_
        End Function
    

        Public Overloads Overrides Function remove(ByVal touchButtonInput_ As TouchButtonInput) As Boolean
        Dim isRemoved As Boolean = MyBase.remove(touchButtonInput_)
        Me.f_listString = JR.toString(Me.f_list)
        Me.f_string = JR.toString(New StringMaker().append(Me.f_listString).append(Me.f_appendText))
        Return isRemoved
        End Function
    

        Public Overloads Overrides Sub add(ByVal touchButtonInput_ As TouchButtonInput)
        MyBase.add(touchButtonInput_)
        Me.f_listString = JR.toString(Me.f_list)
        Me.f_string = JR.toString(New StringMaker().append(Me.f_listString).append(Me.f_appendText))
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.f_string
        End Function
    End Class

End Namespace

