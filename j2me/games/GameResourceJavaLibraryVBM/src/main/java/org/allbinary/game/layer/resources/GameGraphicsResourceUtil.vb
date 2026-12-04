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

    Public Class GameGraphicsResourceUtil
        Public f_logUtil As LogUtil
        Public f_SPRITE As String
        Public f_QUARTER As String
        Public f_name As String
        Public Shared f_instance As Object

        Shared Sub New()
            GameGraphicsResourceUtil.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameGraphicsResourceUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_SPRITE = "_sprite"
            Me.f_QUARTER = "_quarter"
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Shared Overloads Function getInstance() As GameGraphicsResourceUtil
        If JR.same(GameGraphicsResourceUtil.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameGraphicsResourceUtil.f_instance = New GameGraphicsResourceUtil()
        End If
        Return CType(GameGraphicsResourceUtil.f_instance, GameGraphicsResourceUtil)
        End Function
    

        Public Sub New()
            Me.jfields_GameGraphicsResourceUtil()
        Try
            Me.f_name = Me.getString()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getString() As String
        Dim graphicsFeatureFactory_ As GraphicsFeatureFactory = GraphicsFeatureFactory.getInstance()
        Dim graphicsFeature_ As GraphicsFeature = graphicsFeatureFactory_.f_NONE
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(graphicsFeatureFactory_.f_IMAGE_TO_ARRAY_GRAPHICS) Then
            graphicsFeature_ = graphicsFeatureFactory_.f_IMAGE_TO_ARRAY_GRAPHICS
        ElseIf features_.isFeature(graphicsFeatureFactory_.f_SPRITE_FULL_GRAPHICS) Then
            graphicsFeature_ = graphicsFeatureFactory_.f_SPRITE_FULL_GRAPHICS
        ElseIf features_.isFeature(graphicsFeatureFactory_.f_SPRITE_QUARTER_ROTATION_GRAPHICS) Then
            graphicsFeature_ = graphicsFeatureFactory_.f_SPRITE_QUARTER_ROTATION_GRAPHICS
        ElseIf features_.isFeature(graphicsFeatureFactory_.f_IMAGE_ROTATION_ON_THE_FLY) Then
            graphicsFeature_ = graphicsFeatureFactory_.f_IMAGE_ROTATION_ON_THE_FLY
        End If
        Return Me.getStringForFeature(graphicsFeature_)
        End Function
    

        Public Overridable Overloads Function getStringForFeature(ByVal graphicsFeature_ As GraphicsFeature) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim graphicsFeatureFactory_ As GraphicsFeatureFactory = GraphicsFeatureFactory.getInstance()
        stringBuffer.delete(0, stringBuffer.length())
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(graphicsFeatureFactory_.f_VECTOR_GRAPHICS) Then
        ElseIf features_.isFeature(graphicsFeatureFactory_.f_IMAGE_GRAPHICS) Then
            If (JR.same(graphicsFeature_, graphicsFeatureFactory_.f_IMAGE_TO_ARRAY_GRAPHICS)) OrElse (JR.same(graphicsFeature_, graphicsFeatureFactory_.f_IMAGE_ROTATION_ON_THE_FLY)) Then
            ElseIf JR.same(graphicsFeature_, graphicsFeatureFactory_.f_SPRITE_FULL_GRAPHICS) Then
                stringBuffer.append(Me.f_SPRITE)
            ElseIf JR.same(graphicsFeature_, graphicsFeatureFactory_.f_SPRITE_QUARTER_ROTATION_GRAPHICS) Then
                stringBuffer.append(Me.f_QUARTER)
                stringBuffer.append(Me.f_SPRITE)
            Else
                Throw JR.toThrow(New JException("None/Unknown Sub Image Resource Type Specified"))
            End If
        ElseIf OpenGLFeatureUtil.getInstance().isAnyThreed() Then
            stringBuffer.append(CanvasStrings.getInstance().f_OBJ_MODEL)
        Else
            Throw JR.toThrow(New JException("None/Unknown Main Image Resource Type Specified"))
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

