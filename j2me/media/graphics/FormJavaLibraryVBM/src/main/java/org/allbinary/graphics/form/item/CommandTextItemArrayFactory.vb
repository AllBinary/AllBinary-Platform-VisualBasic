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

    Public Class CommandTextItemArrayFactory
        Public f_list As BasicArrayList
        Public f_visitorInterface As Visitor

        Private Sub jfields_CommandTextItemArrayFactory()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal visitorInterface_ As Visitor)
            Me.jfields_CommandTextItemArrayFactory()
        Me.f_visitorInterface = visitorInterface_
        End Sub
    

        Public Overloads Function getInstance(ByVal vector As Object, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor) As ABCustomItem()
        Dim vectorUtil_ As VectorUtil = VectorUtil.getInstance()
        Dim size As Integer = vectorUtil_.getSize(vector)
        Me.f_list.clear()
        Dim textItem As CommandTextItem = Nothing
        Dim priorityLimit As Integer = 7
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim isLargeEnoughDisplayForBigMenu As Boolean = (displayInfo.isPortrait() AndAlso (displayInfo.getLastHeight() >= ScreenInfo.getInstance().f_MEDIUM_WIDTH)) OrElse ((Not (displayInfo.isPortrait())) AndAlso (displayInfo.getLastWidth() >= ScreenInfo.getInstance().f_MEDIUM_WIDTH))
        If (Not (isLargeEnoughDisplayForBigMenu)) AndAlso (size > 3) Then
            priorityLimit = 3
        End If
        Dim command_ As Command = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            command_ = CType(vectorUtil_.elementAt(vector, index), Command)
            If command_.getPriority() < priorityLimit Then
                Dim aBoolean As Object = CObj(Me.f_visitorInterface.visit(command_))
                If JR.booleanValue(aBoolean) Then
                    textItem = New CommandTextItem(command_, LcduiImageItem.f_LAYOUT_DEFAULT, StringUtil.getInstance().f_EMPTY_STRING, backgroundBasicColor, foregroundBasicColor)
                    Me.f_list.add(textItem)
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim textItemArray As ABCustomItem() = New ABCustomItem((Me.f_list.size()) - 1) {}
        Dim size2 As Integer = textItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            textItemArray(index) = CType(Me.f_list.f_objectArray(index), ABCustomItem)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return textItemArray
        End Function
    End Class

End Namespace

