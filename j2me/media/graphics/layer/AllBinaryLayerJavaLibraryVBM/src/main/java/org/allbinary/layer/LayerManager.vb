' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class LayerManager
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_systemWrapper As ABSystemWrapper
        Public f_tsUtil As TsUtil
        Public f_layerManagerLogging As LayerManagerLoggingBase
        Public f_list As BasicArrayList
        Public f_anyType As SynchObject

        Private Sub jfields_LayerManager()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_systemWrapper = ABSystemWrapper.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_list = New BasicArrayListD()
            Me.f_anyType = New SynchObject()
        End Sub
    

        Public Sub New(ByVal layerManagerLogging As LayerManagerLoggingBase)
            Me.jfields_LayerManager()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_layerManagerLogging = layerManagerLogging
        End Sub
    

        Public Overridable Overloads Function contains(ByVal layerInterface As AllBinaryLayer) As Boolean
        Return Me.f_list.contains(layerInterface)
        End Function
    

        Public Overridable Overloads Sub update(ByVal layerInterface As AllBinaryLayer)
        Dim had As Boolean = Me.f_list.remove(layerInterface)
        If had Then
            Dim nextLayerInterface As AllBinaryLayer = Nothing
            Dim size As Integer = Me.f_list.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                nextLayerInterface = CType(Me.f_list.[get](index), AllBinaryLayer)
                If layerInterface.getZP() > nextLayerInterface.getZP() Then
                    Me.f_list.addAt(index, layerInterface)
                    Return
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.f_list.add(layerInterface)
        End If
        End Sub
    

        Public Overridable Overloads Sub insert(ByVal layerInterface As AllBinaryLayer)
        Dim nextLayerInterface As AllBinaryLayer = Nothing
        Dim size As Integer = Me.f_list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextLayerInterface = CType(Me.f_list.[get](index), AllBinaryLayer)
            If layerInterface.getZP() > nextLayerInterface.getZP() Then
                Me.appendAt(layerInterface, index)
                Return
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.append(layerInterface)
        End Sub
    

        Public Overridable Overloads Sub append(ByVal layerInterface As AllBinaryLayer)
        Me.f_layerManagerLogging.append(layerInterface)
        Me.f_list.add(layerInterface)
        End Sub
    

        Public Overridable Overloads Sub appendAt(ByVal layerInterface As AllBinaryLayer, ByVal index As Integer)
        Me.f_layerManagerLogging.appendAt(layerInterface, index)
        Me.f_list.addAt(index, layerInterface)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal layerInterface As AllBinaryLayer)
        If True Then
            Me.f_layerManagerLogging.remove(layerInterface)
            Dim result As Boolean = Me.f_list.remove(layerInterface)
            Me.f_layerManagerLogging.removeResult(Me, layerInterface, result)
        End If
        End Sub
    

        Public Overridable Overloads Function getLayerAt(ByVal index As Integer) As Layer
        Return CType(Me.f_list.f_objectArray(index), Layer)
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_list.size()
        End Function
    

        Public Overridable Overloads Sub cleanup()
        If True Then
            Me.f_list.clear()
            Me.f_layerManagerLogging.clear()
            Me.f_tsUtil.gc()
            Me.f_tsUtil.gc()
        End If
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal g As Graphics, ByVal x As Integer, ByVal y As Integer)
        If True Then
            Dim comp As Layer = Nothing
            If True Then
            Dim index As Integer = Me.f_list.size()
            Do While (JR.preDec(index)) >= 0
                comp = CType(Me.f_list.f_objectArray(index), Layer)
                If (comp IsNot Nothing) AndAlso comp.isVisible() Then
                    comp.paint(g)
                End If
            jcontinue3:
            Loop
            End If
            jbreak3:
        End If
        End Sub
    End Class

End Namespace

