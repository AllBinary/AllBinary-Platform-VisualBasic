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

    Public Class LayerManagerEvent
        Inherits AllBinaryEventObject
        Public f_layerInterface As AllBinaryLayer
        Public f_crud As String

        Private Sub jfields_LayerManagerEvent()
            Me.f_layerInterface = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End Sub
    

        Public Sub New(ByVal layerManager_ As LayerManager, ByVal crud As String)
            MyBase.New(layerManager_)
            Me.jfields_LayerManagerEvent()
        
        Me.f_crud = crud
        End Sub
    

        Public Overridable Overloads Function getLayerInterface() As AllBinaryLayer
        Return Me.f_layerInterface
        End Function
    

        Public Overridable Overloads Sub setLayerInterface(ByVal layerInterface_ As AllBinaryLayer)
        Me.f_layerInterface = layerInterface_
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("LayerManagerEvent: " & ChrW(10) & ""))
        stringBuffer.append("LayerInterface: ")
        stringBuffer.append(JR.toString(Me.getLayerInterface()))
        stringBuffer.append(("" & ChrW(10) & "CRUD: "))
        stringBuffer.append(Me.f_crud)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

