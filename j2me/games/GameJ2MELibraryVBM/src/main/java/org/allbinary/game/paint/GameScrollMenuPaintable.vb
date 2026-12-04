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

    Public Class GameScrollMenuPaintable
        Inherits BasicGameDemoPaintable
        Implements ColorChangeListener
    

        Public Sub New(ByVal mainDemoStatePaintable As Paintable, ByVal ownershipPaintable As Paintable, ByVal helpPaintableInterface As Paintable, ByVal basicColor_ As BasicColor)
            MyBase.New(mainDemoStatePaintable, ownershipPaintable, helpPaintableInterface)
        
        Me.setColor(basicColor_)
        ColorChangeEventHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overloads Overrides Sub setState(ByVal state As Integer)
        Me.setCurrentStatePaintable(Me.getMainDemoStatePaintable())
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        End Sub
    

        Public Overridable Overloads Sub setColor(ByVal basicColor_ As BasicColor)
        Dim mainGameDemoStatePaintable_ As MainGameDemoStatePaintable = CType(Me.getMainDemoStatePaintable(), MainGameDemoStatePaintable)
        Dim formPaintable_ As FormPaintable = CType(mainGameDemoStatePaintable_.getMenuPaintableInterface(), FormPaintable)
        Dim scrollSelectionForm_ As ScrollSelectionForm = CType(formPaintable_.getForm(), ScrollSelectionForm)
        mainGameDemoStatePaintable_.getOwnershipPaintableInterface().setBasicColorP(basicColor_)
        scrollSelectionForm_.setButtonBasicColor(basicColor_)
        Dim item As ABTextItem = Nothing
        Dim stringComponent As ABStringComponent = Nothing
        If True Then
        Dim index As Integer = scrollSelectionForm_.size() - 1
        Do While index >= 0
            item = CType(scrollSelectionForm_.[get](index), ABTextItem)
            stringComponent = item.getLabelStringComponent()
            If stringComponent IsNot Nothing Then
                stringComponent.setForegroundBasicColor(basicColor_)
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

