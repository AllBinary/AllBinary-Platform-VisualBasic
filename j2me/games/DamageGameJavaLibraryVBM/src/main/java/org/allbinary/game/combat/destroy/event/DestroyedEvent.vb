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

    Public Class DestroyedEvent
        Inherits AllBinaryEventObject
        Public f_allBinaryGameCanvas As AllBinaryGameCanvas
        Public f_allBinaryLayerInterface As AllBinaryLayer

        Private Sub jfields_DestroyedEvent()
            Me.f_allBinaryGameCanvas = NullGameCanvas.getInstance()
            Me.f_allBinaryLayerInterface = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End Sub
    

        Public Sub New(ByVal combatGameCanvas As AllBinaryGameCanvas)
            MyBase.New(DestroyedEventHandler.getInstance())
            Me.jfields_DestroyedEvent()
        
        Me.setAllBinaryGameCanvas(combatGameCanvas)
        End Sub
    

        Public Overridable Overloads Function getAllBinaryGameCanvas() As AllBinaryGameCanvas
        Return Me.f_allBinaryGameCanvas
        End Function
    

        Public Overridable Overloads Function getLayerInterface() As AllBinaryLayer
        Return Me.f_allBinaryLayerInterface
        End Function
    

        Public Overloads Sub setAllBinaryGameCanvas(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        Me.f_allBinaryGameCanvas = allBinaryGameCanvas_
        End Sub
    

        Public Overridable Overloads Sub setLayerInterfaceForCircularStaticPool(ByVal allBinaryLayerInterface As AllBinaryLayer)
        Me.f_allBinaryLayerInterface = allBinaryLayerInterface
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("DestroyedEvent: " & ChrW(10) & ""))
        stringBuffer.append("AllBinaryLayerInterface: ")
        stringBuffer.append(JR.toString(Me.f_allBinaryLayerInterface))
        stringBuffer.append(("" & ChrW(10) & "AllBinaryGameCanvas: "))
        stringBuffer.append(StringUtil.getInstance().toString(Me.getAllBinaryGameCanvas()))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

