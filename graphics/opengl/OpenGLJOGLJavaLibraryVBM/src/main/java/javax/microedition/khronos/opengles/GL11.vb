' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Interface GL11
        Inherits GL10
        Overloads Sub glBindBuffer(ByVal target As Integer, ByVal buffer_ As Integer)
        Overloads Sub glBufferData(ByVal target As Integer, ByVal size As Integer, ByVal data As Buffer, ByVal usage As Integer)
        Overloads Sub glBufferSubData(ByVal target As Integer, ByVal offset As Integer, ByVal size As Integer, ByVal data As Buffer)
        Overloads Sub glClipPlanef(ByVal plane As Integer, ByVal equation As Single(), ByVal offset As Integer)
        Overloads Sub glClipPlanef(ByVal plane As Integer, ByVal equation As FloatBuffer)
        Overloads Sub glColor4ub(ByVal red As SByte, ByVal green As SByte, ByVal blue As SByte, ByVal alpha As SByte)
        Overloads Sub glColorPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Overloads Sub glDeleteBuffers(ByVal n As Integer, ByVal buffers As Integer(), ByVal offset As Integer)
        Overloads Sub glDeleteBuffers(ByVal n As Integer, ByVal buffers As IntBuffer)
        Overloads Sub glDrawElements(ByVal mode As Integer, ByVal count As Integer, ByVal type As Integer, ByVal offset As Integer)
        Overloads Sub glGenBuffers(ByVal n As Integer, ByVal buffers As Integer(), ByVal offset As Integer)
        Overloads Sub glGenBuffers(ByVal n As Integer, ByVal buffers As IntBuffer)
        Overloads Sub glGetBufferParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Overloads Sub glGetBufferParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Overloads Sub glGetClipPlanef(ByVal pname As Integer, ByVal eqn As Single(), ByVal offset As Integer)
        Overloads Sub glGetClipPlanef(ByVal pname As Integer, ByVal eqn As FloatBuffer)
        Overloads Sub glGetFloatv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glGetFloatv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glGetLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glGetLightfv(ByVal light As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glGetMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glGetMaterialfv(ByVal face As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glGetTexEnviv(ByVal env As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Overloads Sub glGetTexEnviv(ByVal env As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Overloads Sub glGetTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glGetTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glGetTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Overloads Sub glGetTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Overloads Function glIsBuffer(ByVal buffer_ As Integer) As Boolean
        Overloads Function glIsEnabled(ByVal cap As Integer) As Boolean
        Overloads Function glIsTexture(ByVal texture As Integer) As Boolean
        Overloads Sub glNormalPointer(ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Overloads Sub glPointParameterf(ByVal pname As Integer, ByVal param As Single)
        Overloads Sub glPointParameterfv(ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glPointParameterfv(ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glTexCoordPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Overloads Sub glTexEnvi(ByVal target As Integer, ByVal pname As Integer, ByVal param As Integer)
        Overloads Sub glTexEnviv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Overloads Sub glTexEnviv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Overloads Sub glTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Single(), ByVal offset As Integer)
        Overloads Sub glTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal params As FloatBuffer)
        Overloads Sub glTexParameteri(ByVal target As Integer, ByVal pname As Integer, ByVal param As Integer)
        Overloads Sub glTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As Integer(), ByVal offset As Integer)
        Overloads Sub glTexParameteriv(ByVal target As Integer, ByVal pname As Integer, ByVal params As IntBuffer)
        Overloads Sub glVertexPointer(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Class JStatic
        Public Const f_GL_ACTIVE_TEXTURE As Integer = 34016
        Public Const f_GL_ADD_SIGNED As Integer = 34164
        Public Const f_GL_ALPHA_SCALE As Integer = 3356
        Public Const f_GL_ALPHA_TEST_FUNC As Integer = 3009
        Public Const f_GL_ALPHA_TEST_REF As Integer = 3010
        Public Const f_GL_ARRAY_BUFFER As Integer = 34962
        Public Const f_GL_ARRAY_BUFFER_BINDING As Integer = 34964
        Public Const f_GL_BLEND_DST As Integer = 3040
        Public Const f_GL_BLEND_SRC As Integer = 3041
        Public Const f_GL_BUFFER_ACCESS As Integer = 35003
        Public Const f_GL_BUFFER_SIZE As Integer = 34660
        Public Const f_GL_BUFFER_USAGE As Integer = 34661
        Public Const f_GL_CLIENT_ACTIVE_TEXTURE As Integer = 34017
        Public Const f_GL_CLIP_PLANE0 As Integer = 12288
        Public Const f_GL_CLIP_PLANE1 As Integer = 12289
        Public Const f_GL_CLIP_PLANE2 As Integer = 12290
        Public Const f_GL_CLIP_PLANE3 As Integer = 12291
        Public Const f_GL_CLIP_PLANE4 As Integer = 12292
        Public Const f_GL_CLIP_PLANE5 As Integer = 12293
        Public Const f_GL_COLOR_ARRAY_BUFFER_BINDING As Integer = 34968
        Public Const f_GL_COLOR_ARRAY_POINTER As Integer = 32912
        Public Const f_GL_COLOR_ARRAY_SIZE As Integer = 32897
        Public Const f_GL_COLOR_ARRAY_STRIDE As Integer = 32899
        Public Const f_GL_COLOR_ARRAY_TYPE As Integer = 32898
        Public Const f_GL_COLOR_CLEAR_VALUE As Integer = 3106
        Public Const f_GL_COLOR_WRITEMASK As Integer = 3107
        Public Const f_GL_COMBINE As Integer = 34160
        Public Const f_GL_COMBINE_ALPHA As Integer = 34162
        Public Const f_GL_COMBINE_RGB As Integer = 34161
        Public Const f_GL_CONSTANT As Integer = 34166
        Public Const f_GL_COORD_REPLACE_OES As Integer = 34914
        Public Const f_GL_CULL_FACE_MODE As Integer = 2885
        Public Const f_GL_CURRENT_COLOR As Integer = 2816
        Public Const f_GL_CURRENT_NORMAL As Integer = 2818
        Public Const f_GL_CURRENT_TEXTURE_COORDS As Integer = 2819
        Public Const f_GL_DEPTH_CLEAR_VALUE As Integer = 2931
        Public Const f_GL_DEPTH_FUNC As Integer = 2932
        Public Const f_GL_DEPTH_RANGE As Integer = 2928
        Public Const f_GL_DEPTH_WRITEMASK As Integer = 2930
        Public Const f_GL_DOT3_RGB As Integer = 34478
        Public Const f_GL_DOT3_RGBA As Integer = 34479
        Public Const f_GL_DYNAMIC_DRAW As Integer = 35048
        Public Const f_GL_ELEMENT_ARRAY_BUFFER As Integer = 34963
        Public Const f_GL_ELEMENT_ARRAY_BUFFER_BINDING As Integer = 34965
        Public Const f_GL_FRONT_FACE As Integer = 2886
        Public Const f_GL_GENERATE_MIPMAP As Integer = 33169
        Public Const f_GL_GENERATE_MIPMAP_HINT As Integer = 33170
        Public Const f_GL_INTERPOLATE As Integer = 34165
        Public Const f_GL_LINE_WIDTH As Integer = 2849
        Public Const f_GL_LOGIC_OP_MODE As Integer = 3056
        Public Const f_GL_MATRIX_MODE As Integer = 2976
        Public Const f_GL_MAX_CLIP_PLANES As Integer = 3378
        Public Const f_GL_MODELVIEW_MATRIX As Integer = 2982
        Public Const f_GL_MODELVIEW_MATRIX_FLOAT_AS_INT_BITS_OES As Integer = 35213
        Public Const f_GL_MODELVIEW_STACK_DEPTH As Integer = 2979
        Public Const f_GL_NORMAL_ARRAY_BUFFER_BINDING As Integer = 34967
        Public Const f_GL_NORMAL_ARRAY_POINTER As Integer = 32911
        Public Const f_GL_NORMAL_ARRAY_STRIDE As Integer = 32895
        Public Const f_GL_NORMAL_ARRAY_TYPE As Integer = 32894
        Public Const f_GL_OPERAND0_ALPHA As Integer = 34200
        Public Const f_GL_OPERAND0_RGB As Integer = 34192
        Public Const f_GL_OPERAND1_ALPHA As Integer = 34201
        Public Const f_GL_OPERAND1_RGB As Integer = 34193
        Public Const f_GL_OPERAND2_ALPHA As Integer = 34202
        Public Const f_GL_OPERAND2_RGB As Integer = 34194
        Public Const f_GL_POINT_DISTANCE_ATTENUATION As Integer = 33065
        Public Const f_GL_POINT_FADE_THRESHOLD_SIZE As Integer = 33064
        Public Const f_GL_POINT_SIZE As Integer = 2833
        Public Const f_GL_POINT_SIZE_ARRAY_BUFFER_BINDING_OES As Integer = 35743
        Public Const f_GL_POINT_SIZE_ARRAY_OES As Integer = 35740
        Public Const f_GL_POINT_SIZE_ARRAY_POINTER_OES As Integer = 35212
        Public Const f_GL_POINT_SIZE_ARRAY_STRIDE_OES As Integer = 35211
        Public Const f_GL_POINT_SIZE_ARRAY_TYPE_OES As Integer = 35210
        Public Const f_GL_POINT_SIZE_MAX As Integer = 33063
        Public Const f_GL_POINT_SIZE_MIN As Integer = 33062
        Public Const f_GL_POINT_SPRITE_OES As Integer = 34913
        Public Const f_GL_POLYGON_OFFSET_FACTOR As Integer = 32824
        Public Const f_GL_POLYGON_OFFSET_UNITS As Integer = 10752
        Public Const f_GL_PREVIOUS As Integer = 34168
        Public Const f_GL_PRIMARY_COLOR As Integer = 34167
        Public Const f_GL_PROJECTION_MATRIX As Integer = 2983
        Public Const f_GL_PROJECTION_MATRIX_FLOAT_AS_INT_BITS_OES As Integer = 35214
        Public Const f_GL_PROJECTION_STACK_DEPTH As Integer = 2980
        Public Const f_GL_RGB_SCALE As Integer = 34163
        Public Const f_GL_SAMPLE_BUFFERS As Integer = 32936
        Public Const f_GL_SAMPLE_COVERAGE_INVERT As Integer = 32939
        Public Const f_GL_SAMPLE_COVERAGE_VALUE As Integer = 32938
        Public Const f_GL_SAMPLES As Integer = 32937
        Public Const f_GL_SCISSOR_BOX As Integer = 3088
        Public Const f_GL_SHADE_MODEL As Integer = 2900
        Public Const f_GL_SRC0_ALPHA As Integer = 34184
        Public Const f_GL_SRC0_RGB As Integer = 34176
        Public Const f_GL_SRC1_ALPHA As Integer = 34185
        Public Const f_GL_SRC1_RGB As Integer = 34177
        Public Const f_GL_SRC2_ALPHA As Integer = 34186
        Public Const f_GL_SRC2_RGB As Integer = 34178
        Public Const f_GL_STATIC_DRAW As Integer = 35044
        Public Const f_GL_STENCIL_CLEAR_VALUE As Integer = 2961
        Public Const f_GL_STENCIL_FAIL As Integer = 2964
        Public Const f_GL_STENCIL_FUNC As Integer = 2962
        Public Const f_GL_STENCIL_PASS_DEPTH_FAIL As Integer = 2965
        Public Const f_GL_STENCIL_PASS_DEPTH_PASS As Integer = 2966
        Public Const f_GL_STENCIL_REF As Integer = 2967
        Public Const f_GL_STENCIL_VALUE_MASK As Integer = 2963
        Public Const f_GL_STENCIL_WRITEMASK As Integer = 2968
        Public Const f_GL_SUBTRACT As Integer = 34023
        Public Const f_GL_TEXTURE_BINDING_2D As Integer = 32873
        Public Const f_GL_TEXTURE_COORD_ARRAY_BUFFER_BINDING As Integer = 34970
        Public Const f_GL_TEXTURE_COORD_ARRAY_POINTER As Integer = 32914
        Public Const f_GL_TEXTURE_COORD_ARRAY_SIZE As Integer = 32904
        Public Const f_GL_TEXTURE_COORD_ARRAY_STRIDE As Integer = 32906
        Public Const f_GL_TEXTURE_COORD_ARRAY_TYPE As Integer = 32905
        Public Const f_GL_TEXTURE_MATRIX As Integer = 2984
        Public Const f_GL_TEXTURE_MATRIX_FLOAT_AS_INT_BITS_OES As Integer = 35215
        Public Const f_GL_TEXTURE_STACK_DEPTH As Integer = 2981
        Public Const f_GL_VERTEX_ARRAY_BUFFER_BINDING As Integer = 34966
        Public Const f_GL_VERTEX_ARRAY_POINTER As Integer = 32910
        Public Const f_GL_VERTEX_ARRAY_SIZE As Integer = 32890
        Public Const f_GL_VERTEX_ARRAY_STRIDE As Integer = 32892
        Public Const f_GL_VERTEX_ARRAY_TYPE As Integer = 32891
        Public Const f_GL_VIEWPORT As Integer = 2978
        Public Const f_GL_WRITE_ONLY As Integer = 35001
        End Class
    End Interface

End Namespace

