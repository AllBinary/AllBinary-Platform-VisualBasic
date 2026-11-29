' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Interface GL10
        Inherits GL
        Overloads Sub glActiveTexture(ByVal texture As Integer)
        Overloads Sub glAlphaFunc(ByVal func As Integer, ByVal ref As Single)
        Overloads Sub glBindTexture(ByVal target As Integer, ByVal texture As Integer)
        Overloads Sub glBlendFunc(ByVal sfactor As Integer, ByVal dfactor As Integer)
        Overloads Sub glClear(ByVal mask As Integer)
        Overloads Sub glClearColor(ByVal red As Single, ByVal green As Single, ByVal blue As Single, ByVal alpha As Single)
        Overloads Sub glClearDepthf(ByVal depth As Single)
        Overloads Sub glClearStencil(ByVal s As Integer)
        Overloads Sub glClientActiveTexture(ByVal texture As Integer)
        Overloads Sub glColor4f(ByVal red As Single, ByVal green As Single, ByVal blue As Single, ByVal alpha As Single)
        Overloads Sub glColorMask(ByVal red As Boolean, ByVal green As Boolean, ByVal blue As Boolean, ByVal alpha As Boolean)
        Overloads Sub glColorPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Overloads Sub glCompressedTexImage2D(ByVal target As Integer, ByVal level As Integer, ByVal internalformat As Integer, ByVal width As Integer, ByVal height As Integer, ByVal border As Integer, ByVal imageSize As Integer, ByVal data As Buffer)
        Overloads Sub glCompressedTexSubImage2D(ByVal target As Integer, ByVal level As Integer, ByVal xoffset As Integer, ByVal yoffset As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Integer, ByVal imageSize As Integer, ByVal data As Buffer)
        Overloads Sub glCopyTexImage2D(ByVal target As Integer, ByVal level As Integer, ByVal internalformat As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal border As Integer)
        Overloads Sub glCopyTexSubImage2D(ByVal target As Integer, ByVal level As Integer, ByVal xoffset As Integer, ByVal yoffset As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Overloads Sub glCullFace(ByVal mode As Integer)
        Overloads Sub glDeleteTextures(ByVal n As Integer, ByVal textures As Integer(), ByVal offset As Integer)
        Overloads Sub glDeleteTextures(ByVal n As Integer, ByVal textures As IntBuffer)
        Overloads Sub glDepthFunc(ByVal func As Integer)
        Overloads Sub glDepthMask(ByVal flag As Boolean)
        Overloads Sub glDepthRangef(ByVal zNear As Single, ByVal zFar As Single)
        Overloads Sub glDisable(ByVal cap As Integer)
        Overloads Sub glDisableClientState(ByVal array As Integer)
        Overloads Sub glDrawArrays(ByVal mode As Integer, ByVal first As Integer, ByVal count As Integer)
        Overloads Sub glDrawElements(ByVal mode As Integer, ByVal count As Integer, ByVal type As Integer, ByVal indices As Buffer)
        Overloads Sub glEnable(ByVal cap As Integer)
        Overloads Sub glEnableClientState(ByVal array As Integer)
        Overloads Sub glFinish()
        Overloads Sub glFlush()
        Overloads Sub glFogf(ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glFogfv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glFogfv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glFrontFace(ByVal mode As Integer)
        Overloads Sub glFrustumf(ByVal left As Single, ByVal right As Single, ByVal bottom As Single, ByVal top As Single, ByVal zNear As Single, ByVal zFar As Single)
        Overloads Sub glGenTextures(ByVal n As Integer, ByVal textures As Integer(), ByVal offset As Integer)
        Overloads Sub glGenTextures(ByVal n As Integer, ByVal textures As IntBuffer)
        Overloads Function glGetError() As Integer
        Overloads Sub glGetIntegerv(ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Overloads Sub glGetIntegerv(ByVal pname As Integer, ByVal params As IntBuffer)
        Overloads Function glGetString(ByVal name As Integer) As String
        Overloads Sub glHint(ByVal target As Integer, ByVal mode As Integer)
        Overloads Sub glLightModelf(ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glLightModelfv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glLightModelfv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glLightf(ByVal light As Integer, ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glLineWidth(ByVal width As Single)
        Overloads Sub glLoadIdentity()
        Overloads Sub glLoadMatrixf(ByVal m As Single(), ByVal offset As Integer)
        Overloads Sub glLoadMatrixf(ByVal m As FloatBuffer)
        Overloads Sub glLogicOp(ByVal opcode As Integer)
        Overloads Sub glMaterialf(ByVal face As Integer, ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glMatrixMode(ByVal mode As Integer)
        Overloads Sub glMultMatrixf(ByVal m As Single(), ByVal offset As Integer)
        Overloads Sub glMultMatrixf(ByVal m As FloatBuffer)
        Overloads Sub glMultiTexCoord4f(ByVal target As Integer, ByVal s As Single, ByVal t As Single, ByVal r As Single, ByVal q As Single)
        Overloads Sub glNormal3f(ByVal nx As Single, ByVal ny As Single, ByVal nz As Single)
        Overloads Sub glNormalPointer(ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Overloads Sub glOrthof(ByVal left As Single, ByVal right As Single, ByVal bottom As Single, ByVal top As Single, ByVal zNear As Single, ByVal zFar As Single)
        Overloads Sub glPixelStorei(ByVal pname As Integer, ByVal param As Integer)
        Overloads Sub glPointSize(ByVal size As Single)
        Overloads Sub glPolygonOffset(ByVal factor As Single, ByVal units As Single)
        Overloads Sub glPopMatrix()
        Overloads Sub glPushMatrix()
        Overloads Sub glReadPixels(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Integer, ByVal type As Integer, ByVal pixels As Buffer)
        Overloads Sub glRotatef(ByVal angle As Single, ByVal x As Single, ByVal y As Single, ByVal z As Single)
        Overloads Sub glRotatex(ByVal angle As Integer, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Overloads Sub glSampleCoverage(ByVal value As Single, ByVal invert As Boolean)
        Overloads Sub glScalef(ByVal x As Single, ByVal y As Single, ByVal z As Single)
        Overloads Sub glScalex(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Overloads Sub glScissor(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Overloads Sub glShadeModel(ByVal mode As Integer)
        Overloads Sub glStencilFunc(ByVal func As Integer, ByVal ref As Integer, ByVal mask As Integer)
        Overloads Sub glStencilMask(ByVal mask As Integer)
        Overloads Sub glStencilOp(ByVal fail As Integer, ByVal zfail As Integer, ByVal zpass As Integer)
        Overloads Sub glTexCoordPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Overloads Sub glTexEnvf(ByVal target As Integer, ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glTexEnvfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glTexEnvfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glTexImage2D(ByVal target As Integer, ByVal level As Integer, ByVal internalformat As Integer, ByVal width As Integer, ByVal height As Integer, ByVal border As Integer, ByVal format As Integer, ByVal type As Integer, ByVal pixels As Buffer)
        Overloads Sub glTexParameterf(ByVal target As Integer, ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glTexParameteri(ByVal target As Integer, ByVal pname As Integer, ByVal param As Integer)
        Overloads Sub glTexSubImage2D(ByVal target As Integer, ByVal level As Integer, ByVal xoffset As Integer, ByVal yoffset As Integer, ByVal width As Integer, ByVal height As Integer, ByVal format As Integer, ByVal type As Integer, ByVal pixels As Buffer)
        Overloads Sub glTranslatef(ByVal x As Single, ByVal y As Single, ByVal z As Single)
        Overloads Sub glVertexPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Overloads Sub glViewport(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Overloads Sub glBegin(ByVal i As Integer)
        Overloads Sub glEnd()
        Overloads Sub glVertex3f(ByVal f As Single, ByVal f2 As Single, ByVal f3 As Single)
        Overloads Sub glPolygonMode(ByVal i As Integer, ByVal i1 As Integer)
        Class JStatic
        Public Const f_GL_ADD As Integer = 260
        Public Const f_GL_ALIASED_LINE_WIDTH_RANGE As Integer = 33902
        Public Const f_GL_ALIASED_POINT_SIZE_RANGE As Integer = 33901
        Public Const f_GL_ALPHA As Integer = 6406
        Public Const f_GL_ALPHA_BITS As Integer = 3413
        Public Const f_GL_ALPHA_TEST As Integer = 3008
        Public Const f_GL_ALWAYS As Integer = 519
        Public Const f_GL_AMBIENT As Integer = 4608
        Public Const f_GL_AMBIENT_AND_DIFFUSE As Integer = 5634
        Public Const f_GL_AND As Integer = 5377
        Public Const f_GL_AND_INVERTED As Integer = 5380
        Public Const f_GL_AND_REVERSE As Integer = 5378
        Public Const f_GL_BACK As Integer = 1029
        Public Const f_GL_BLEND As Integer = 3042
        Public Const f_GL_BLUE_BITS As Integer = 3412
        Public Const f_GL_BYTE As Integer = 5120
        Public Const f_GL_CCW As Integer = 2305
        Public Const f_GL_CLAMP_TO_EDGE As Integer = 33071
        Public Const f_GL_CLEAR As Integer = 5376
        Public Const f_GL_COLOR_ARRAY As Integer = 32886
        Public Const f_GL_COLOR_BUFFER_BIT As Integer = 16384
        Public Const f_GL_COLOR_LOGIC_OP As Integer = 3058
        Public Const f_GL_COLOR_MATERIAL As Integer = 2903
        Public Const f_GL_COMPRESSED_TEXTURE_FORMATS As Integer = 34467
        Public Const f_GL_CONSTANT_ATTENUATION As Integer = 4615
        Public Const f_GL_COPY As Integer = 5379
        Public Const f_GL_COPY_INVERTED As Integer = 5388
        Public Const f_GL_CULL_FACE As Integer = 2884
        Public Const f_GL_CW As Integer = 2304
        Public Const f_GL_DECAL As Integer = 8449
        Public Const f_GL_DECR As Integer = 7683
        Public Const f_GL_DEPTH_BITS As Integer = 3414
        Public Const f_GL_DEPTH_BUFFER_BIT As Integer = 256
        Public Const f_GL_DEPTH_TEST As Integer = 2929
        Public Const f_GL_DIFFUSE As Integer = 4609
        Public Const f_GL_DITHER As Integer = 3024
        Public Const f_GL_DONT_CARE As Integer = 4352
        Public Const f_GL_DST_ALPHA As Integer = 772
        Public Const f_GL_DST_COLOR As Integer = 774
        Public Const f_GL_EMISSION As Integer = 5632
        Public Const f_GL_EQUAL As Integer = 514
        Public Const f_GL_EQUIV As Integer = 5385
        Public Const f_GL_EXP As Integer = 2048
        Public Const f_GL_EXP2 As Integer = 2049
        Public Const f_GL_EXTENSIONS As Integer = 7939
        Public Const f_GL_FALSE As Integer = 0
        Public Const f_GL_FASTEST As Integer = 4353
        Public Const f_GL_FIXED As Integer = 5132
        Public Const f_GL_FLAT As Integer = 7424
        Public Const f_GL_FLOAT As Integer = 5126
        Public Const f_GL_FOG As Integer = 2912
        Public Const f_GL_FOG_COLOR As Integer = 2918
        Public Const f_GL_FOG_DENSITY As Integer = 2914
        Public Const f_GL_FOG_END As Integer = 2916
        Public Const f_GL_FOG_HINT As Integer = 3156
        Public Const f_GL_FOG_MODE As Integer = 2917
        Public Const f_GL_FOG_START As Integer = 2915
        Public Const f_GL_FRONT As Integer = 1028
        Public Const f_GL_FRONT_AND_BACK As Integer = 1032
        Public Const f_GL_GEQUAL As Integer = 518
        Public Const f_GL_GREATER As Integer = 516
        Public Const f_GL_GREEN_BITS As Integer = 3411
        Public Const f_GL_IMPLEMENTATION_COLOR_READ_FORMAT_OES As Integer = 35739
        Public Const f_GL_IMPLEMENTATION_COLOR_READ_TYPE_OES As Integer = 35738
        Public Const f_GL_INCR As Integer = 7682
        Public Const f_GL_INVALID_ENUM As Integer = 1280
        Public Const f_GL_INVALID_OPERATION As Integer = 1282
        Public Const f_GL_INVALID_VALUE As Integer = 1281
        Public Const f_GL_INVERT As Integer = 5386
        Public Const f_GL_KEEP As Integer = 7680
        Public Const f_GL_LEQUAL As Integer = 515
        Public Const f_GL_LESS As Integer = 513
        Public Const f_GL_LIGHT_MODEL_AMBIENT As Integer = 2899
        Public Const f_GL_LIGHT_MODEL_TWO_SIDE As Integer = 2898
        Public Const f_GL_LIGHT0 As Integer = 16384
        Public Const f_GL_LIGHT1 As Integer = 16385
        Public Const f_GL_LIGHT2 As Integer = 16386
        Public Const f_GL_LIGHT3 As Integer = 16387
        Public Const f_GL_LIGHT4 As Integer = 16388
        Public Const f_GL_LIGHT5 As Integer = 16389
        Public Const f_GL_LIGHT6 As Integer = 16390
        Public Const f_GL_LIGHT7 As Integer = 16391
        Public Const f_GL_LIGHTING As Integer = 2896
        Public Const f_GL_LINE_LOOP As Integer = 2
        Public Const f_GL_LINE_SMOOTH As Integer = 2848
        Public Const f_GL_LINE_SMOOTH_HINT As Integer = 3154
        Public Const f_GL_LINE_STRIP As Integer = 3
        Public Const f_GL_LINEAR As Integer = 9729
        Public Const f_GL_LINEAR_ATTENUATION As Integer = 4616
        Public Const f_GL_LINEAR_MIPMAP_LINEAR As Integer = 9987
        Public Const f_GL_LINEAR_MIPMAP_NEAREST As Integer = 9985
        Public Const f_GL_LINES As Integer = 1
        Public Const f_GL_LUMINANCE As Integer = 6409
        Public Const f_GL_LUMINANCE_ALPHA As Integer = 6410
        Public Const f_GL_MAX_ELEMENTS_INDICES As Integer = 33001
        Public Const f_GL_MAX_ELEMENTS_VERTICES As Integer = 33000
        Public Const f_GL_MAX_LIGHTS As Integer = 3377
        Public Const f_GL_MAX_MODELVIEW_STACK_DEPTH As Integer = 3382
        Public Const f_GL_MAX_PROJECTION_STACK_DEPTH As Integer = 3384
        Public Const f_GL_MAX_TEXTURE_SIZE As Integer = 3379
        Public Const f_GL_MAX_TEXTURE_STACK_DEPTH As Integer = 3385
        Public Const f_GL_MAX_TEXTURE_UNITS As Integer = 34018
        Public Const f_GL_MAX_VIEWPORT_DIMS As Integer = 3386
        Public Const f_GL_MODELVIEW As Integer = 5888
        Public Const f_GL_MODULATE As Integer = 8448
        Public Const f_GL_MULTISAMPLE As Integer = 32925
        Public Const f_GL_NAND As Integer = 5390
        Public Const f_GL_NEAREST As Integer = 9728
        Public Const f_GL_NEAREST_MIPMAP_LINEAR As Integer = 9986
        Public Const f_GL_NEAREST_MIPMAP_NEAREST As Integer = 9984
        Public Const f_GL_NEVER As Integer = 512
        Public Const f_GL_NICEST As Integer = 4354
        Public Const f_GL_NO_ERROR As Integer = 0
        Public Const f_GL_NOOP As Integer = 5381
        Public Const f_GL_NOR As Integer = 5384
        Public Const f_GL_NORMAL_ARRAY As Integer = 32885
        Public Const f_GL_NORMALIZE As Integer = 2977
        Public Const f_GL_NOTEQUAL As Integer = 517
        Public Const f_GL_NUM_COMPRESSED_TEXTURE_FORMATS As Integer = 34466
        Public Const f_GL_ONE As Integer = 1
        Public Const f_GL_ONE_MINUS_DST_ALPHA As Integer = 773
        Public Const f_GL_ONE_MINUS_DST_COLOR As Integer = 775
        Public Const f_GL_ONE_MINUS_SRC_ALPHA As Integer = 771
        Public Const f_GL_ONE_MINUS_SRC_COLOR As Integer = 769
        Public Const f_GL_OR As Integer = 5383
        Public Const f_GL_OR_INVERTED As Integer = 5389
        Public Const f_GL_OR_REVERSE As Integer = 5387
        Public Const f_GL_OUT_OF_MEMORY As Integer = 1285
        Public Const f_GL_PACK_ALIGNMENT As Integer = 3333
        Public Const f_GL_PALETTE4_R5_G6_B5_OES As Integer = 35730
        Public Const f_GL_PALETTE4_RGB5_A1_OES As Integer = 35732
        Public Const f_GL_PALETTE4_RGB8_OES As Integer = 35728
        Public Const f_GL_PALETTE4_RGBA4_OES As Integer = 35731
        Public Const f_GL_PALETTE4_RGBA8_OES As Integer = 35729
        Public Const f_GL_PALETTE8_R5_G6_B5_OES As Integer = 35735
        Public Const f_GL_PALETTE8_RGB5_A1_OES As Integer = 35737
        Public Const f_GL_PALETTE8_RGB8_OES As Integer = 35733
        Public Const f_GL_PALETTE8_RGBA4_OES As Integer = 35736
        Public Const f_GL_PALETTE8_RGBA8_OES As Integer = 35734
        Public Const f_GL_PERSPECTIVE_CORRECTION_HINT As Integer = 3152
        Public Const f_GL_POINT_SMOOTH As Integer = 2832
        Public Const f_GL_POINT_SMOOTH_HINT As Integer = 3153
        Public Const f_GL_POINTS As Integer = 0
        Public Const f_GL_POINT_FADE_THRESHOLD_SIZE As Integer = 33064
        Public Const f_GL_POINT_SIZE As Integer = 2833
        Public Const f_GL_POLYGON_OFFSET_FILL As Integer = 32823
        Public Const f_GL_POLYGON_SMOOTH_HINT As Integer = 3155
        Public Const f_GL_POSITION As Integer = 4611
        Public Const f_GL_PROJECTION As Integer = 5889
        Public Const f_GL_QUADRATIC_ATTENUATION As Integer = 4617
        Public Const f_GL_RED_BITS As Integer = 3410
        Public Const f_GL_RENDERER As Integer = 7937
        Public Const f_GL_REPEAT As Integer = 10497
        Public Const f_GL_REPLACE As Integer = 7681
        Public Const f_GL_RESCALE_NORMAL As Integer = 32826
        Public Const f_GL_RGB As Integer = 6407
        Public Const f_GL_RGBA As Integer = 6408
        Public Const f_GL_SAMPLE_ALPHA_TO_COVERAGE As Integer = 32926
        Public Const f_GL_SAMPLE_ALPHA_TO_ONE As Integer = 32927
        Public Const f_GL_SAMPLE_COVERAGE As Integer = 32928
        Public Const f_GL_SCISSOR_TEST As Integer = 3089
        Public Const f_GL_SET As Integer = 5391
        Public Const f_GL_SHININESS As Integer = 5633
        Public Const f_GL_SHORT As Integer = 5122
        Public Const f_GL_SMOOTH As Integer = 7425
        Public Const f_GL_SMOOTH_LINE_WIDTH_RANGE As Integer = 2850
        Public Const f_GL_SMOOTH_POINT_SIZE_RANGE As Integer = 2834
        Public Const f_GL_SPECULAR As Integer = 4610
        Public Const f_GL_SPOT_CUTOFF As Integer = 4614
        Public Const f_GL_SPOT_DIRECTION As Integer = 4612
        Public Const f_GL_SPOT_EXPONENT As Integer = 4613
        Public Const f_GL_SRC_ALPHA As Integer = 770
        Public Const f_GL_SRC_ALPHA_SATURATE As Integer = 776
        Public Const f_GL_SRC_COLOR As Integer = 768
        Public Const f_GL_STACK_OVERFLOW As Integer = 1283
        Public Const f_GL_STACK_UNDERFLOW As Integer = 1284
        Public Const f_GL_STENCIL_BITS As Integer = 3415
        Public Const f_GL_STENCIL_BUFFER_BIT As Integer = 1024
        Public Const f_GL_STENCIL_TEST As Integer = 2960
        Public Const f_GL_SUBPIXEL_BITS As Integer = 3408
        Public Const f_GL_TEXTURE As Integer = 5890
        Public Const f_GL_TEXTURE_2D As Integer = 3553
        Public Const f_GL_TEXTURE_COORD_ARRAY As Integer = 32888
        Public Const f_GL_TEXTURE_ENV As Integer = 8960
        Public Const f_GL_TEXTURE_ENV_COLOR As Integer = 8705
        Public Const f_GL_TEXTURE_ENV_MODE As Integer = 8704
        Public Const f_GL_TEXTURE_MAG_FILTER As Integer = 10240
        Public Const f_GL_TEXTURE_MIN_FILTER As Integer = 10241
        Public Const f_GL_TEXTURE_WRAP_S As Integer = 10242
        Public Const f_GL_TEXTURE_WRAP_T As Integer = 10243
        Public Const f_GL_TEXTURE0 As Integer = 33984
        Public Const f_GL_TEXTURE1 As Integer = 33985
        Public Const f_GL_TEXTURE2 As Integer = 33986
        Public Const f_GL_TEXTURE3 As Integer = 33987
        Public Const f_GL_TEXTURE4 As Integer = 33988
        Public Const f_GL_TEXTURE5 As Integer = 33989
        Public Const f_GL_TEXTURE6 As Integer = 33990
        Public Const f_GL_TEXTURE7 As Integer = 33991
        Public Const f_GL_TEXTURE8 As Integer = 33992
        Public Const f_GL_TEXTURE9 As Integer = 33993
        Public Const f_GL_TEXTURE10 As Integer = 33994
        Public Const f_GL_TEXTURE11 As Integer = 33995
        Public Const f_GL_TEXTURE12 As Integer = 33996
        Public Const f_GL_TEXTURE13 As Integer = 33997
        Public Const f_GL_TEXTURE14 As Integer = 33998
        Public Const f_GL_TEXTURE15 As Integer = 33999
        Public Const f_GL_TEXTURE16 As Integer = 34000
        Public Const f_GL_TEXTURE17 As Integer = 34001
        Public Const f_GL_TEXTURE18 As Integer = 34002
        Public Const f_GL_TEXTURE19 As Integer = 34003
        Public Const f_GL_TEXTURE20 As Integer = 34004
        Public Const f_GL_TEXTURE21 As Integer = 34005
        Public Const f_GL_TEXTURE22 As Integer = 34006
        Public Const f_GL_TEXTURE23 As Integer = 34007
        Public Const f_GL_TEXTURE24 As Integer = 34008
        Public Const f_GL_TEXTURE25 As Integer = 34009
        Public Const f_GL_TEXTURE26 As Integer = 34010
        Public Const f_GL_TEXTURE27 As Integer = 34011
        Public Const f_GL_TEXTURE28 As Integer = 34012
        Public Const f_GL_TEXTURE29 As Integer = 34013
        Public Const f_GL_TEXTURE30 As Integer = 34014
        Public Const f_GL_TEXTURE31 As Integer = 34015
        Public Const f_GL_TRIANGLE_FAN As Integer = 6
        Public Const f_GL_TRIANGLE_STRIP As Integer = 5
        Public Const f_GL_TRIANGLES As Integer = 4
        Public Const f_GL_TRUE As Integer = 1
        Public Const f_GL_UNPACK_ALIGNMENT As Integer = 3317
        Public Const f_GL_UNSIGNED_BYTE As Integer = 5121
        Public Const f_GL_UNSIGNED_SHORT As Integer = 5123
        Public Const f_GL_UNSIGNED_SHORT_4_4_4_4 As Integer = 32819
        Public Const f_GL_UNSIGNED_SHORT_5_5_5_1 As Integer = 32820
        Public Const f_GL_UNSIGNED_SHORT_5_6_5 As Integer = 33635
        Public Const f_GL_VENDOR As Integer = 7936
        Public Const f_GL_VERSION As Integer = 7938
        Public Const f_GL_VERTEX_ARRAY As Integer = 32884
        Public Const f_GL_XOR As Integer = 5382
        Public Const f_GL_ZERO As Integer = 0
        End Class
    End Interface

End Namespace

