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

    Public Class OpenGLCapabilities
        Public f_logUtil As LogUtil
        Public f_CUSTOM_GL_SURFACE_VIEW As Boolean
        Public f_stringUtil As StringUtil
        Public f_initialized As Boolean
        Public f_glVersionString As String
        Public f_glShaderVersionString As String
        Public f_shaderVersion As Integer
        Public f_glRenderer As String
        Public f_glVendor As String
        Public f_glExtensions As String
        Public f_possiblyAccelerated As Boolean
        Public f_acceleratedString As String
        Public f_maxTextureSize As Integer
        Public f_VERSION_1_0 As String
        Public f_VERSION_1_1 As String
        Public f_VERSION_2_0 As String
        Public f_VERSION_3_0 As String
        Public f_VERSION_3_1 As String
        Public f_VERSION_3_2 As String
        Public f_VERSION_HIGHER_THAN_EXISTS As String
        Public f_VERSION_UNK As String
        Public f_GL_EXT_GPU_SHADER_100 As String
        Public f_GL_EXT_GPU_SHADER4 As String
        Public f_glVersion As String
        Public f_glInstanceVersion As String
        Public f_glExtensionDrawTexture As Boolean
        Public f_glThreedDrawTexture As Boolean
        Public f_glExtensionGPUShader4 As Boolean
        Public f_glExtensionGPUShader100 As Boolean
        Public f_vertexBufferObjectSupport As Boolean
        Public Shared f_instance As OpenGLCapabilities

        Shared Sub New()
            OpenGLCapabilities.f_instance = New OpenGLCapabilities()
        End Sub

        Private Sub jfields_OpenGLCapabilities()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_CUSTOM_GL_SURFACE_VIEW = True
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_initialized = False
            Me.f_glVersionString = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_glShaderVersionString = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_shaderVersion = 0
            Me.f_glRenderer = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_glVendor = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_glExtensions = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_acceleratedString = Me.f_stringUtil.f_EMPTY_STRING
            Me.f_maxTextureSize = 64
            Me.f_VERSION_1_0 = "1.0"
            Me.f_VERSION_1_1 = "1.1"
            Me.f_VERSION_2_0 = "2.0"
            Me.f_VERSION_3_0 = "3.0"
            Me.f_VERSION_3_1 = "3.1"
            Me.f_VERSION_3_2 = "3.2"
            Me.f_VERSION_HIGHER_THAN_EXISTS = "999.999"
            Me.f_VERSION_UNK = "Unk"
            Me.f_GL_EXT_GPU_SHADER_100 = "GL_ARB_shading_language_100"
            Me.f_GL_EXT_GPU_SHADER4 = "GL_EXT_gpu_shader4"
            Me.f_glVersion = Me.f_glVersionString
            Me.f_glInstanceVersion = Me.f_VERSION_UNK
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLCapabilities
        Return OpenGLCapabilities.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OpenGLCapabilities()
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function
    

        Public Overloads Sub requireInitialization()
        End Sub
    

        Public Overridable Overloads Sub initCapabilities(ByVal gl_ As GL10)
        Dim METHOD_NAME As String = "initGLCapabilities"
        Try
            Dim features_ As Features = Features.getInstance()
            Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            Dim openGLImageSpecificFactory_ As OpenGLImageSpecificFactory = OpenGLImageSpecificFactory.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            Me.f_glVersionString = gl_.glGetString(GL10.JStatic.f_GL_VERSION)
            Dim GL_SHADING_LANGUAGE_VERSION As Integer = &H8b8c
            Me.f_glShaderVersionString = gl_.glGetString(GL_SHADING_LANGUAGE_VERSION)
            If Me.f_glShaderVersionString Is Nothing Then
                Me.f_glShaderVersionString = Me.f_stringUtil.f_EMPTY_STRING
            End If
            Try
                If (Me.f_glShaderVersionString IsNot Nothing) AndAlso (JString.indexOf(Me.f_glShaderVersionString, "."c) >= 0) Then
                    Dim startIndex As Integer = JString.lastIndexOf(Me.f_glShaderVersionString, AscW(" "c))
                    If startIndex >= 0 Then
                        Me.f_glShaderVersionString = JString.substring(Me.f_glShaderVersionString, startIndex + 1)
                    End If
                    Me.f_shaderVersion = JInteger.parseInt(JString.replace(Me.f_glShaderVersionString, CommonSeps.getInstance().f_PERIOD, StringUtil.getInstance().f_EMPTY_STRING))
                End If
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, METHOD_NAME, e)
                Else
                    Throw
                End If
            End Try
            Me.f_glRenderer = gl_.glGetString(GL10.JStatic.f_GL_RENDERER)
            Me.f_glVendor = gl_.glGetString(GL10.JStatic.f_GL_VENDOR)
            Me.f_glExtensions = gl_.glGetString(GL10.JStatic.f_GL_EXTENSIONS)
            If JString.indexOf(Me.f_glExtensions, Me.f_GL_EXT_GPU_SHADER_100) >= 0 Then
                Me.f_glExtensionGPUShader100 = True
            Else
                Me.f_glExtensionGPUShader100 = False
            End If
            If JString.indexOf(Me.f_glExtensions, Me.f_GL_EXT_GPU_SHADER4) >= 0 Then
                Me.f_glExtensionGPUShader4 = True
            Else
                Me.f_glExtensionGPUShader4 = False
            End If
            If Me.f_glRenderer Is Nothing Then
                Me.f_glRenderer = Me.f_stringUtil.f_EMPTY_STRING
            End If
            If JString.indexOf(JString.toLowerCase(Me.f_glRenderer), "pixelflinger") >= 0 Then
                Me.f_acceleratedString = "Probably Not for " & JR.str(Me.f_glRenderer)
                Me.f_possiblyAccelerated = False
            Else
                Me.f_acceleratedString = "Probably for " & JR.str(Me.f_glRenderer)
                Me.f_possiblyAccelerated = True
            End If
            Me.f_glExtensionDrawTexture = False
            If Me.f_glVersionString Is Nothing Then
                Me.f_glVersionString = Me.f_stringUtil.f_EMPTY_STRING
                Me.f_glVersion = Me.f_VERSION_UNK
            ElseIf JString.indexOf(Me.f_glVersionString, " 1.0") >= 0 Then
                Me.f_glVersion = Me.f_VERSION_1_0
            ElseIf JString.indexOf(Me.f_glVersionString, " 1.1") >= 0 Then
                Me.f_glVersion = Me.f_VERSION_1_1
            Else
                Me.f_glVersion = Me.f_VERSION_UNK
            End If
            If TypeOf gl_ Is GL11 Then
                Me.f_glInstanceVersion = Me.f_VERSION_1_1
            ElseIf TypeOf gl_ Is GL10 Then
                Me.f_glInstanceVersion = Me.f_VERSION_1_0
            End If
            If Me.f_glVendor Is Nothing Then
                Me.f_glVendor = Me.f_stringUtil.f_EMPTY_STRING
            End If
            If Me.f_glExtensions Is Nothing Then
                Me.f_glExtensions = Me.f_stringUtil.f_EMPTY_STRING
            End If
            If Me.f_possiblyAccelerated Then
                PreLogUtil.put(JR.toString(New StringMaker().append("VBO:?").appendboolean((JR.sameString(Me.f_glInstanceVersion, Me.f_VERSION_1_1))).append("||").appendboolean(Me.isExtension(openGLFeatureFactory_.f_OPENGL_VERTEX_BUFFER_OBJECT))), Me, METHOD_NAME)
                If ((JR.sameString(Me.f_glInstanceVersion, Me.f_VERSION_1_1)) OrElse Me.isExtension(openGLFeatureFactory_.f_OPENGL_VERTEX_BUFFER_OBJECT)) Then
                    If AndroidUtil.isAndroid() Then
                        PreLogUtil.put("VBO implementation was detected, but disabled by default for Android", Me, METHOD_NAME)
                    Else
                        PreLogUtil.put("VBO implementation was detected, but disabled for now", Me, METHOD_NAME)
                    End If
                End If
            End If
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            If features_.isDefault(openGLFeatureFactory_.f_OPENGL_AUTO_SELECT) Then
                If Me.f_vertexBufferObjectSupport Then
                    openGLImageSpecificFactory_.setImageFactory(New OpenGLESGL11VBOImageFactory())
                Else
                    stringBuffer.append("OpenGL is on but ")
                    stringBuffer.append(stringUtil_.toString(openGLFeatureFactory_.f_OPENGL_DRAW_TEXTURE))
                    stringBuffer.append(" was not available")
                    PreLogUtil.put(JR.toString(stringBuffer), Me, METHOD_NAME)
                    openGLImageSpecificFactory_.setImageFactory(New OpenGLESGL10ImageFactory())
                End If
            Else
                stringBuffer.append(stringUtil_.toString(openGLFeatureFactory_.f_OPENGL_AUTO_SELECT))
                stringBuffer.append(" is not on")
                PreLogUtil.put(JR.toString(stringBuffer), Me, METHOD_NAME)
                openGLImageSpecificFactory_.setImageFactory(New OpenGLESGL10ImageFactory())
            End If
            Dim maxTextureSizeArray As Integer() = New Integer((1) - 1) {}
            gl_.glGetIntegerv(GL10.JStatic.f_GL_MAX_TEXTURE_SIZE, maxTextureSizeArray, 0)
            Me.f_maxTextureSize = maxTextureSizeArray(0)
            Me.f_initialized = True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function isExtension(ByVal gameFeature As OpenGLFeature) As Boolean
        Dim index As Integer = JString.indexOf(Me.f_glExtensions, gameFeature.getName())
        If index >= 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isGlExtensionDrawTexture() As Boolean
        Me.requireInitialization()
        Return Me.f_glExtensionDrawTexture
        End Function
    

        Public Overridable Overloads Function isGlExtensionGPUShader100() As Boolean
        Return Me.f_glExtensionGPUShader100
        End Function
    

        Public Overridable Overloads Function isGlExtensionGPUShader4() As Boolean
        Me.requireInitialization()
        Return Me.f_glExtensionGPUShader4
        End Function
    

        Public Overridable Overloads Function getGlVersion() As String
        Me.requireInitialization()
        Return Me.f_glVersion
        End Function
    

        Public Overridable Overloads Function getGlVersionString() As String
        Me.requireInitialization()
        Return Me.f_glVersionString
        End Function
    

        Public Overridable Overloads Function getGlShaderVersion() As String
        Me.requireInitialization()
        Return Me.f_glShaderVersionString
        End Function
    

        Public Overridable Overloads Function isGlThreedDrawTexture() As Boolean
        Me.requireInitialization()
        Return Me.f_glThreedDrawTexture
        End Function
    

        Public Overridable Overloads Function getGlRenderer() As String
        Me.requireInitialization()
        Return Me.f_glRenderer
        End Function
    

        Public Overridable Overloads Function isVertexBufferObjectSupport() As Boolean
        Me.requireInitialization()
        Return Me.f_vertexBufferObjectSupport
        End Function
    

        Public Overridable Overloads Function isTextureSizeValid(ByVal widthAndHeight As Integer) As Boolean
        Me.requireInitialization()
        If Me.f_maxTextureSize >= widthAndHeight Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("GL_VERSION: ")
        stringBuffer.append(Me.f_glVersionString)
        stringBuffer.append(" GL_SHADING_LANGUAGE_VERSION: ")
        stringBuffer.append(Me.f_glShaderVersionString)
        stringBuffer.append(" GL_RENDERER: ")
        stringBuffer.append(Me.f_glRenderer)
        stringBuffer.append(" GL_VENDOR: ")
        stringBuffer.append(Me.f_glVendor)
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(" Is Accelerated: ")
        stringBuffer.append(Me.f_acceleratedString)
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(" VBO Support: ")
        stringBuffer.appendboolean(Me.isVertexBufferObjectSupport())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(" Max Texture Size: ")
        stringBuffer.appendint(Me.f_maxTextureSize)
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(" GL_EXTENSIONS: ")
        Try
            Dim tokenizer_ As Tokenizer = New Tokenizer(commonSeps_.f_SPACE)
            Dim list As BasicArrayList = tokenizer_.getTokensFromString(Me.f_glExtensions, New BasicArrayListD())
            Dim size As Integer = list.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                stringBuffer.append(commonSeps_.f_NEW_LINE)
                stringBuffer.append(Me.f_stringUtil.toString(list.f_objectArray(index)))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_TOSTRING, e)
            Else
                Throw
            End If
        End Try
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

