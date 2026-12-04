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
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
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
                logUtil_.putF(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_END_METHOD_NAME)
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
            Dim abToGBUtil_ As ABToGBUtil = ABToGBUtil.getInstance()
            Dim abCanvas As AllBinaryGameCanvas = CType(abToGBUtil_.f_abCanvas, AllBinaryGameCanvas)
            Do While (Me.f_loadNowList.isEmpty() AndAlso ((Not (abCanvas.isInitialized())) OrElse (abCanvas.isInitialized() AndAlso Me.f_hasAnyLazyAnimationFactories))) AndAlso (Not (Me.f_progressEnded))
                Thread.sleep(120)
            jcontinue1:
            Loop
            jbreak1:
            Me.f_firstTime = False
        End If
        End Sub
    

        Public Overridable Overloads Sub loadImageForAnimation()
        Dim lazyImageRotationAnimation_ As LazyImageRotationAnimation = Nothing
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
                        lazyImageRotationAnimation_ = CType(Me.f_loadAfterList.[get](0), LazyImageRotationAnimation)
                        If Me.loadImageForLazyAnimation(lazyImageRotationAnimation_) Then
                            Me.f_loadAfterList.remove(lazyImageRotationAnimation_)
                        End If
                    End If
                Else
                    lazyImageRotationAnimation_ = CType(Me.f_loadSoonList.[get](0), LazyImageRotationAnimation)
                    If Me.loadImageForLazyAnimation(lazyImageRotationAnimation_) Then
                        Me.f_loadSoonList.remove(lazyImageRotationAnimation_)
                    End If
                End If
                Return
            End If
            lazyImageRotationAnimation_ = CType(Me.f_loadNowList.[get](0), LazyImageRotationAnimation)
        End If
        If Me.loadImageForLazyAnimation(lazyImageRotationAnimation_) Then
            If True Then
                Me.f_loadNowList.remove(lazyImageRotationAnimation_)
            End If
            If lazyImageRotationAnimation_.f_layoutIndex <> 0 Then
                Dim list_ As BasicArrayList = Me.getAssociated(lazyImageRotationAnimation_)
                If True Then
                    Dim size As Integer = list_.size()
                    If size > 0 Then
                        Me.f_loadSoonList.addAllList(list_)
                    End If
                End If
            End If
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            Dim isHTML As Boolean = J2MEUtil.isHTML()
            If Me.f_loadNowList.isEmpty() AndAlso ((Not (isHTML)) OrElse Me.f_firstTime) Then
                progressCanvas_.endFromInitialLazyLoadingComplete()
            Else
                If (Me.f_totalLoaded Mod 10) = 0 Then
                    progressCanvas_.addNormalPortion(1, Me.f_LOAD_IMAGE_FOR_ANIMATION)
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
            Dim lazyImageRotationAnimation_ As LazyImageRotationAnimation = Nothing
            If True Then
                If Not (Me.f_loadAfterList.isEmpty()) Then
                lazyImageRotationAnimation_ = CType(Me.f_loadAfterList.removeAt(0), LazyImageRotationAnimation)
                End If
            End If
            If lazyImageRotationAnimation_ IsNot Nothing Then
                Me.loadImageForLazyAnimation(lazyImageRotationAnimation_)
            End If
        jcontinue4:
        Loop
        jbreak4:
        End Sub
    

        Public Overloads Function loadImageForLazyAnimation(ByVal lazyImageRotationAnimation_ As LazyImageRotationAnimation) As Boolean
        Dim image_ As Image = lazyImageRotationAnimation_.f_animationInterfaceFactoryInterface.getImage()
        If Me.loadImage(image_) Then
            lazyImageRotationAnimation_.setRealAnimation()
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Sub loadNextImage()
        Dim image_ As Image = Nothing
        If True Then
            If Me.f_loadList.size() = 0 Then
                Return
            End If
            image_ = CType(Me.f_loadList.removeAt(0), Image)
        End If
        Me.loadImage(image_)
        End Sub
    

        Public Overloads Function loadImage(ByVal image_ As Image) As Boolean
        If image_.isReady() Then
            Return True
        Else
            If image_.getImage() IsNot Nothing Then
                If image_.setReady() Then
                    If image_.isReady() Then
                        Me.f_totalLoaded += 1
                        Return True
                    End If
                End If
            Else
                Dim key As String = image_.getName()
                Dim image2 As Image = Me.creatImage(key)
                If image2.isReady() Then
                    Me.init(image_, image2)
                    Return True
                Else
                    image_.setImage(image2.getImage())
                End If
            End If
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub init(ByVal image_ As Image, ByVal image2 As Image)
        image_.init(image2.getImage())
        End Sub
    

        Public Overridable Overloads Function creatImage(ByVal key As String) As Image
        Dim inputStream_ As InputStream = Me.f_resourceUtil.getResourceAsStream(key)
        Dim image_ As Image = ImageFactory.getInstance().createImageFromInputStream(inputStream_)
        image_.setName(key)
        Return image_
        End Function
    

        Public Overloads Overrides Function [get](ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Dim foundIndex As Integer = Me.getIndexWH(width, height)
        Dim image_ As Image = Me.getFromAvailable(foundIndex, width, height)
        If JR.same(image_, NullImage.f_NULL_IMAGE) Then
            Me.f_volume = Me.f_volume + (width * height)
            If Me.f_volume > 32000 Then
                Me.f_tsUtil.gc()
                Me.f_volume = 0
            End If
            image_ = Me.createImage(caller, width, height)
            If Me.f_nextIndex > (Me.f_widths.Length - 1) Then
                If foundIndex = (-1) Then
                    foundIndex = Me.f_nextIndex
                    Me.f_widths(Me.f_nextIndex) = width
                    Me.f_heights(Me.f_nextIndex) = height
                    Me.f_nextIndex += 1
                End If
                Me.f_listOfList(foundIndex).add(image_)
            End If
        End If
        Return image_
        End Function
    

        Public Overloads Overrides Function getWithKey(ByVal key As Object) As Image
        Dim image_ As Image = Me.getImage(key)
        If JR.same(image_, NullImage.f_NULL_IMAGE) Then
            Dim inputStream_ As InputStream = Nothing
            Try
                image_ = Me.createImageFromInputStream(key, inputStream_)
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                Me.f_logUtil.put("Exception: Trying Again After GC", Me, Me.f_commonStrings.f_GET, e)
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("InputStream: ").append(StringUtil.getInstance().toString(inputStream_))), Me, Me.f_commonStrings.f_GET)
                Me.f_tsUtil.gc()
                Me.f_tsUtil.gc()
                Me.f_logUtil.putF(Memory.getInfo(), Me, Me.f_commonStrings.f_GET)
                Thread.sleep(100)
                image_ = Me.createImageFromInputStream(key, inputStream_)
                Else
                    Throw
                End If
            End Try
            Me.f_hashtable.put(key, image_)
        End If
        Return image_
        End Function
    

        Public Overridable Overloads Function getIndex(ByVal key As Object) As Integer
        Dim gdResources_ As GDResources = GDResources.getInstance()
        Dim resourceStringArray As String() = gdResources_.f_resourceStringArray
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
    

        Public Overloads Overrides Function createImageFromInputStream(ByVal key As Object, ByVal inputStream_ As InputStream) As Image
        Dim gdLazyResources_ As GDLazyResources = GDLazyResources.getInstance()
        Dim resourceStringArray As String() = gdLazyResources_.f_requiredResourcesBeforeLoadingArray
        Dim size As Integer = resourceStringArray.Length
        If True Then
        Dim index_f As Integer = 0
        Do While index_f < size
            If JR.same(key, resourceStringArray(index_f)) Then
                Return Me.creatImage(CType(key, String))
            End If
        jcontinue7:
            index_f += 1
        Loop
        End If
        jbreak7:
        Me.runTask()
        Dim index As Integer = Me.getIndex(key)
        Dim width As Integer = gdLazyResources_.f_imageResourceWidthArray(index)
        Dim height As Integer = gdLazyResources_.f_imageResourceHeightArray(index)
        Dim image_ As Image = Me.createImageLater(CType(key, String), width, height)
        If True Then
            Me.f_loadList.add(image_)
        End If
        Return image_
        End Function
    

        Public Overridable Overloads Function createImageLater(ByVal key As String, ByVal width As Integer, ByVal height As Integer) As Image
        Return Image.createImageLater(key, width, height)
        End Function
    

        Public Overridable Overloads Function getAssociated(ByVal lazyImageRotationAnimation_ As LazyImageRotationAnimation) As BasicArrayList
        Dim list_ As BasicArrayList = New BasicArrayListD()
        If True Then
            Dim lazyImageRotationAnimation2 As LazyImageRotationAnimation = Nothing
            Dim size As Integer = Me.f_loadAfterList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                lazyImageRotationAnimation2 = CType(Me.f_loadAfterList.[get](index), LazyImageRotationAnimation)
                If lazyImageRotationAnimation2.f_instanceId = lazyImageRotationAnimation_.f_instanceId Then
                    list_.add(lazyImageRotationAnimation2)
                End If
            jcontinue8:
                index += 1
            Loop
            End If
            jbreak8:
            Dim size2 As Integer = list_.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size2
                Me.f_loadAfterList.remove(list_.[get](index))
            jcontinue9:
                index += 1
            Loop
            End If
            jbreak9:
        End If
        Return list_
        End Function
    

        Public Overridable Overloads Sub add(ByVal lazyImageRotationAnimation_ As LazyImageRotationAnimation)
        If True Then
            Me.f_loadAfterList.add(lazyImageRotationAnimation_)
        End If
        End Sub
    

        Public Overridable Overloads Sub insertFirst(ByVal lazyImageRotationAnimation_ As LazyImageRotationAnimation)
        If Me.f_loadNowList.contains(lazyImageRotationAnimation_) Then
        Else
            If True Then
                Me.f_loadNowList.add(lazyImageRotationAnimation_)
                Me.f_loadAfterList.remove(lazyImageRotationAnimation_)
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
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            progressCanvas_.endIfPaintedSinceStart()
        End Sub
    End Class

    Public Class HTMLEndProcessor
        Inherits Processor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub process()
            Dim size As Integer = Me.f_gdResources.f_currentLayoutRequiredTotal
            If size = 0 Then
                Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
                progressCanvas_.endIfPaintedSinceStart()
            ElseIf Me.f_totalLoaded > (size \ 12) Then
                Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
                progressCanvas_.endIfPaintedSinceStart()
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

