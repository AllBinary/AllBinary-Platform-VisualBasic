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

    Public Class ImageCache
        Inherits ImageCacheBase
        Public f_tsUtil As TsUtil
        Public f_concurrentImageLoadingProcessor As BaseImageLoadingProcessor
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_resourceUtil As ResourceUtil
        Public f_gameGlobalsFactory As GameGlobalsFactory
        Public f_gdResources As GDResources
        Public f_loadNowList As BasicArrayList
        Public f_loadSoonList As BasicArrayList
        Public f_loadList As BasicArrayList
        Public f_loadAfterList As BasicArrayList
        Public f_lock As SynchObject
        Public f_firstTime As Boolean
        Public f_totalLoaded As Integer
        Public f_progressEnded As Boolean
        Public f_hasAnyLazyAnimationFactories As Boolean
        Public f_processor As Processor
        Public f_endProcessor As Processor
        Public f_LOAD_IMAGE_FOR_ANIMATION As String
        Public Shared f_NULL_IMAGE_CACHE As ImageCache

        Shared Sub New()
            ImageCache.f_NULL_IMAGE_CACHE = New ImageCache()
        End Sub

        Private Sub jfields_ImageCache()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_concurrentImageLoadingProcessor = New ConcurrentImageLoadingProcessor(Me)
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_resourceUtil = ResourceUtil.getInstance()
            Me.f_gameGlobalsFactory = GameGlobalsFactory.getInstance()
            Me.f_gdResources = GDResources.getInstance()
            Me.f_loadNowList = New BasicArrayListD()
            Me.f_loadSoonList = New BasicArrayListD()
            Me.f_loadList = New BasicArrayListD()
            Me.f_loadAfterList = New BasicArrayListD()
            Me.f_lock = New SynchObject()
            Me.f_firstTime = True
            Me.f_totalLoaded = 0
            Me.f_progressEnded = False
            Me.f_hasAnyLazyAnimationFactories = False
            Me.f_processor = New FirstProcessor()
            Me.f_endProcessor = Processor.getInstance()
            Me.f_LOAD_IMAGE_FOR_ANIMATION = "Load Image Animation"
        End Sub
    

        Public Sub New()
            Me.jfields_ImageCache()
        End Sub
    

        Public Overridable Overloads Sub firstProcess()
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Dim isHTML As Boolean = J2MEUtil.isHTML()
        If isHTML Then
            Me.f_processor = Processor.getInstance()
            Me.f_endProcessor = New HTMLEndProcessor()
        Else
            Me.f_processor = New NotHTMLProcessor()
            Me.f_endProcessor = New NotHTMLEndProcessor()
            Try
                Me.runTask()
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_END_METHOD_NAME)
                Else
                    Throw
                End If
            End Try
        End If
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal renderer As Object)
        End Sub
    

        Public Overridable Overloads Sub waitForLoadNow()
        If Me.f_firstTime Then
            Dim abToGBUtil As ABToGBUtil = ABToGBUtil.getInstance()
            Dim abCanvas As AllBinaryGameCanvas = CType(abToGBUtil.f_abCanvas, AllBinaryGameCanvas)
            Do While (Me.f_loadNowList.isEmpty() AndAlso ((Not (abCanvas.isInitialized())) OrElse (abCanvas.isInitialized() AndAlso Me.f_hasAnyLazyAnimationFactories))) AndAlso (Not (Me.f_progressEnded))
                Thread.sleep(120)
            jcontinue1:
            Loop
            jbreak1:
            Me.f_firstTime = False
        End If
        End Sub
    

        Public Overridable Overloads Sub loadImageForAnimation()
        Dim lazyImageRotationAnimation As LazyImageRotationAnimation = Nothing
        If True Then
            If Me.f_loadNowList.isEmpty() Then
                Me.f_endProcessor.process()
                If Me.f_loadSoonList.isEmpty() Then
                    If Me.f_loadAfterList.isEmpty() Then
                        If Me.f_firstTime Then
                        ElseIf Me.f_gameGlobalsFactory.f_newCanvas Then
                        Else
                            Me.loadNextImage()
                        End If
                        Return
                    Else
                        lazyImageRotationAnimation = CType(Me.f_loadAfterList.[get](0), LazyImageRotationAnimation)
                        If Me.loadImageForLazyAnimation(lazyImageRotationAnimation) Then
                            Me.f_loadAfterList.remove(lazyImageRotationAnimation)
                        End If
                    End If
                Else
                    lazyImageRotationAnimation = CType(Me.f_loadSoonList.[get](0), LazyImageRotationAnimation)
                    If Me.loadImageForLazyAnimation(lazyImageRotationAnimation) Then
                        Me.f_loadSoonList.remove(lazyImageRotationAnimation)
                    End If
                End If
                Return
            End If
            lazyImageRotationAnimation = CType(Me.f_loadNowList.[get](0), LazyImageRotationAnimation)
        End If
        If Me.loadImageForLazyAnimation(lazyImageRotationAnimation) Then
            If True Then
                Me.f_loadNowList.remove(lazyImageRotationAnimation)
            End If
            If lazyImageRotationAnimation.f_layoutIndex <> 0 Then
                Dim list As BasicArrayList = Me.getAssociated(lazyImageRotationAnimation)
                If True Then
                    Dim size As Integer = list.size()
                    If size > 0 Then
                        Me.f_loadSoonList.addAllList(list)
                    End If
                End If
            End If
            Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
            Dim isHTML As Boolean = J2MEUtil.isHTML()
            If Me.f_loadNowList.isEmpty() AndAlso ((Not (isHTML)) OrElse Me.f_firstTime) Then
                progressCanvas.endFromInitialLazyLoadingComplete()
            Else
                If (Me.f_totalLoaded Mod 10) = 0 Then
                    progressCanvas.addNormalPortion(1, Me.f_LOAD_IMAGE_FOR_ANIMATION)
                End If
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub loadImages()
        Do While (Not (Me.f_loadList.isEmpty())) OrElse (Not (Me.f_loadNowList.isEmpty()))
            Me.loadImageForAnimations()
            Me.loadNextImage()
        jcontinue2:
        Loop
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub loadImageForAnimations()
        Do While Not (Me.f_loadNowList.isEmpty())
            Me.loadImageForAnimation()
        jcontinue3:
        Loop
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub loadRemainingAnimations()
        Do While (Not (Me.f_loadAfterList.isEmpty())) OrElse (Not (Me.f_loadNowList.isEmpty()))
            Do While Not (Me.f_loadNowList.isEmpty())
                Me.loadImageForAnimation()
            jcontinue5:
            Loop
            jbreak5:
            Dim lazyImageRotationAnimation As LazyImageRotationAnimation = Nothing
            If True Then
                If Not (Me.f_loadAfterList.isEmpty()) Then
                lazyImageRotationAnimation = CType(Me.f_loadAfterList.removeAt(0), LazyImageRotationAnimation)
                End If
            End If
            If lazyImageRotationAnimation IsNot Nothing Then
                Me.loadImageForLazyAnimation(lazyImageRotationAnimation)
            End If
        jcontinue4:
        Loop
        jbreak4:
        End Sub
    

        Public Overloads Function loadImageForLazyAnimation(ByVal lazyImageRotationAnimation As LazyImageRotationAnimation) As Boolean
        Dim image As Image = lazyImageRotationAnimation.f_animationInterfaceFactoryInterface.getImage()
        If Me.loadImage(image) Then
            lazyImageRotationAnimation.setRealAnimation()
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Sub loadNextImage()
        Dim image As Image = Nothing
        If True Then
            If Me.f_loadList.size() = 0 Then
                Return
            End If
            image = CType(Me.f_loadList.removeAt(0), Image)
        End If
        Me.loadImage(image)
        End Sub
    

        Public Overloads Function loadImage(ByVal image As Image) As Boolean
        If image.isReady() Then
            Return True
        Else
            If image.getImage() IsNot Nothing Then
                If image.setReady() Then
                    If image.isReady() Then
                        Me.f_totalLoaded += 1
                        Return True
                    End If
                End If
            Else
                Dim key As String = image.getName()
                Dim image2 As Image = Me.creatImage(key)
                If image2.isReady() Then
                    Me.init(image, image2)
                    Return True
                Else
                    image.setImage(image2.getImage())
                End If
            End If
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub init(ByVal image As Image, ByVal image2 As Image)
        image.init(image2.getImage())
        End Sub
    

        Public Overridable Overloads Function creatImage(ByVal key As String) As Image
        Dim inputStream As InputStream = Me.f_resourceUtil.getResourceAsStream(key)
        Dim image As Image = ImageFactory.getInstance().createImageFromInputStream(inputStream)
        image.setName(key)
        Return image
        End Function
    

        Public Overloads Overrides Function [get](ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Dim foundIndex As Integer = Me.getIndexWH(width, height)
        Dim image As Image = Me.getFromAvailable(foundIndex, width, height)
        If JR.same(image, NullImage.f_NULL_IMAGE) Then
            Me.f_volume = Me.f_volume + (width * height)
            If Me.f_volume > 32000 Then
                Me.f_tsUtil.gc()
                Me.f_volume = 0
            End If
            image = Me.createImage(caller, width, height)
            If Me.f_nextIndex > (Me.f_widths.Length - 1) Then
                If foundIndex = (-1) Then
                    foundIndex = Me.f_nextIndex
                    Me.f_widths(Me.f_nextIndex) = width
                    Me.f_heights(Me.f_nextIndex) = height
                    Me.f_nextIndex += 1
                End If
                Me.f_listOfList(foundIndex).add(image)
            End If
        End If
        Return image
        End Function
    

        Public Overloads Overrides Function getWithKey(ByVal key As Object) As Image
        Dim image As Image = Me.getImage(key)
        If JR.same(image, NullImage.f_NULL_IMAGE) Then
            Dim inputStream As InputStream = Nothing
            Try
                image = Me.createImageFromInputStream(key, inputStream)
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Me.f_logUtil.put("Exception: Trying Again After GC", Me, Me.f_commonStrings.f_GET, e)
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("InputStream: ").append(StringUtil.getInstance().toString(inputStream))), Me, Me.f_commonStrings.f_GET)
                Me.f_tsUtil.gc()
                Me.f_tsUtil.gc()
                Me.f_logUtil.putF(Memory.getInfo(), Me, Me.f_commonStrings.f_GET)
                Thread.sleep(100)
                image = Me.createImageFromInputStream(key, inputStream)
                Else
                    Throw
                End If
            End Try
            Me.f_hashtable.put(key, image)
        End If
        Return image
        End Function
    

        Public Overridable Overloads Function getIndex(ByVal key As Object) As Integer
        Dim gdResources As GDResources = GDResources.getInstance()
        Dim resourceStringArray As String() = gdResources.f_resourceStringArray
        Dim size As Integer = resourceStringArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If JR.same(resourceStringArray(index), key) Then
                Return index
            End If
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("unable to find key: ").append(StringUtil.getInstance().toString(key))), Me, Me.f_commonStrings.f_RUN)
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overloads Overrides Function createImageFromInputStream(ByVal key As Object, ByVal inputStream As InputStream) As Image
        Dim gdLazyResources As GDLazyResources = GDLazyResources.getInstance()
        Dim resourceStringArray As String() = gdLazyResources.f_requiredResourcesBeforeLoadingArray
        Dim size As Integer = resourceStringArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If JR.same(key, resourceStringArray(index)) Then
                Return Me.creatImage(CType(key, String))
            End If
        jcontinue7:
            index += 1
        Loop
        End If
        jbreak7:
        Me.runTask()
        Dim index As Integer = Me.getIndex(key)
        Dim width As Integer = gdLazyResources.f_imageResourceWidthArray(index)
        Dim height As Integer = gdLazyResources.f_imageResourceHeightArray(index)
        Dim image As Image = Me.createImageLater(CType(key, String), width, height)
        If True Then
            Me.f_loadList.add(image)
        End If
        Return image
        End Function
    

        Public Overridable Overloads Function createImageLater(ByVal key As String, ByVal width As Integer, ByVal height As Integer) As Image
        Return Image.createImageLater(key, width, height)
        End Function
    

        Public Overridable Overloads Function getAssociated(ByVal lazyImageRotationAnimation As LazyImageRotationAnimation) As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        If True Then
            Dim lazyImageRotationAnimation2 As LazyImageRotationAnimation = Nothing
            Dim size As Integer = Me.f_loadAfterList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                lazyImageRotationAnimation2 = CType(Me.f_loadAfterList.[get](index), LazyImageRotationAnimation)
                If lazyImageRotationAnimation2.f_instanceId = lazyImageRotationAnimation.f_instanceId Then
                    list.add(lazyImageRotationAnimation2)
                End If
            jcontinue8:
                index += 1
            Loop
            End If
            jbreak8:
            Dim size2 As Integer = list.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size2
                Me.f_loadAfterList.remove(list.[get](index))
            jcontinue9:
                index += 1
            Loop
            End If
            jbreak9:
        End If
        Return list
        End Function
    

        Public Overridable Overloads Sub add(ByVal lazyImageRotationAnimation As LazyImageRotationAnimation)
        If True Then
            Me.f_loadAfterList.add(lazyImageRotationAnimation)
        End If
        End Sub
    

        Public Overridable Overloads Sub insertFirst(ByVal lazyImageRotationAnimation As LazyImageRotationAnimation)
        If Me.f_loadNowList.contains(lazyImageRotationAnimation) Then
        Else
            If True Then
                Me.f_loadNowList.add(lazyImageRotationAnimation)
                Me.f_loadAfterList.remove(lazyImageRotationAnimation)
            End If
        End If
        Me.runTask()
        End Sub
    

        Public Overridable Overloads Sub progressEnded()
        Me.f_progressEnded = True
        End Sub
    

        Public Overridable Overloads Sub runTask()
        Me.f_processor.process()
        End Sub
    

        Public Overloads Overrides Sub initProgress()
        If Me.f_firstTime Then
            Me.f_firstTime = False
        End If
        End Sub
    

        Public Overridable Overloads Function isLazy() As Boolean
        Return True
        End Function
    End Class

    Public Class NotHTMLProcessor
        Inherits Processor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub process()
            Me.f_concurrentImageLoadingProcessor.runTask()
        End Sub
    End Class

    Public Class NotHTMLEndProcessor
        Inherits Processor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub process()
            Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
            progressCanvas.endIfPaintedSinceStart()
        End Sub
    End Class

    Public Class HTMLEndProcessor
        Inherits Processor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub process()
            Dim size As Integer = Me.f_gdResources.f_currentLayoutRequiredTotal
            If size = 0 Then
                Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
                progressCanvas.endIfPaintedSinceStart()
            ElseIf Me.f_totalLoaded > (size \ 12) Then
                Dim progressCanvas As ProgressCanvas = ProgressCanvasFactory.getInstance()
                progressCanvas.endIfPaintedSinceStart()
                Me.f_endProcessor = New NotHTMLEndProcessor()
            End If
        End Sub
    End Class

    Public Class FirstProcessor
        Inherits Processor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub process()
            Me.firstProcess()
        End Sub
    End Class

End Namespace

