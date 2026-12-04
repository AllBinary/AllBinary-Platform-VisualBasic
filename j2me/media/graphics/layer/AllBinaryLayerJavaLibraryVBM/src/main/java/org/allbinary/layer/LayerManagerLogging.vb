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

    Public Class LayerManagerLogging
        Inherits LayerManagerLoggingBase
        Public f_logUtil As LogUtil
        Public f_stringBuilder As StringMaker
        Public f_APPEND As String
        Public f_APPEND_ As String
        Public f__AT_ As String
        Public f_ATTEMPT_REMOVE_ As String
        Public f_REMOVE_ As String
        Public f_REMOVE As String
        Public f_DID_NOT_REMOVE As String
        Public f_CLEAR As String
        Public Shared f_instance As LayerManagerLogging
        Public Shared f_removeFailed As Boolean

        Shared Sub New()
            LayerManagerLogging.f_instance = New LayerManagerLogging()
            LayerManagerLogging.f_removeFailed = False
        End Sub

        Public Sub New()
            Me.jfields_LayerManagerLogging()
        End Sub

        Private Sub jfields_LayerManagerLogging()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringBuilder = New StringMaker()
            Me.f_APPEND = "append"
            Me.f_APPEND_ = " append: "
            Me.f__AT_ = " at: "
            Me.f_ATTEMPT_REMOVE_ = " Remove Attempt: "
            Me.f_REMOVE_ = " Remove: "
            Me.f_REMOVE = "remove"
            Me.f_DID_NOT_REMOVE = " Did not remove: "
            Me.f_CLEAR = " Clear List"
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerManagerLogging
        Return LayerManagerLogging.f_instance
        End Function
    

        Public Overloads Overrides Sub append(ByVal layerInterface_ As AllBinaryLayer)
        Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
        Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_APPEND_).append(layerInterface_.getName())), Me, Me.f_APPEND)
        End Sub
    

        Public Overloads Overrides Sub appendAt(ByVal layerInterface_ As AllBinaryLayer, ByVal index As Integer)
        Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
        Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_APPEND_).append(layerInterface_.getName()).append(Me.f__AT_).appendint(index)), Me, Me.f_APPEND)
        End Sub
    

        Public Overloads Overrides Sub remove(ByVal layerInterface_ As AllBinaryLayer)
        If layerInterface_ Is Nothing Then
            Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
            Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_ATTEMPT_REMOVE_).append(StringUtil.getInstance().toString(layerInterface_))), Me, Me.f_REMOVE)
        Else
            Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
            Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_ATTEMPT_REMOVE_).append(layerInterface_.getName())), Me, Me.f_REMOVE)
        End If
        End Sub
    

        Public Overloads Overrides Sub removeResult(ByVal layerManager_ As LayerManager, ByVal layerInterface_ As AllBinaryLayer, ByVal result As Boolean)
        If layerInterface_ Is Nothing Then
            Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
            Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_REMOVE_).append(StringUtil.getInstance().toString(layerInterface_))), Me, Me.f_REMOVE)
        ElseIf result Then
            If LayerManagerLogging.f_removeFailed Then
                Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
                Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_REMOVE_).append(layerInterface_.getName())), Me, Me.f_REMOVE)
            End If
        Else
            Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
            Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_DID_NOT_REMOVE).append(layerInterface_.getName())), Me, Me.f_REMOVE)
            LayerManagerLogging.f_removeFailed = True
        End If
        End Sub
    

        Public Overloads Sub log(ByVal layerManager_ As LayerManager)
        Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
        Dim size As Integer = layerManager_.getSize()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Me.f_stringBuilder.append(JInteger.toHexString(TsUtil.getInstance().hashCode(layerManager_))).append(commonSeps_.f_COLON_SEP)
        Me.f_stringBuilder.appendint(size).append(commonSeps_.f_COLON_SEP)
        Dim allBinaryLayer_ As AllBinaryLayer = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            allBinaryLayer_ = (CType(layerManager_.getLayerAt(index), AllBinaryLayer))
            Me.f_stringBuilder.append(allBinaryLayer_.getName()).append(commonSeps_.f_COMMA)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder), Me, Me.f_REMOVE)
        End Sub
    

        Public Overloads Overrides Sub clear()
        Me.f_stringBuilder.delete(0, Me.f_stringBuilder.length())
        Me.f_logUtil.putF(JR.toString(Me.f_stringBuilder.appendint(TsUtil.getInstance().hashCode(Me)).append(Me.f_CLEAR)), Me, Me.f_CLEAR)
        End Sub
    End Class

End Namespace

