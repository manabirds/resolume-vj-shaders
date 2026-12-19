/*{ "ISFVSN": "2.0", "TYPE": "FF_EFFECT", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.0, "MAX": 0.03 }, { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = uv - 0.5;
    
    float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProg * 6.2831853;
    float audioFactor = (uAudioBass + audioBass) * 0.15;

    float r = length(centerUV);
    float theta = atan(centerUV.y, centerUV.x);
    
    float segmentAngle = 6.2831853 / uSegments;
    theta = mod(theta, segmentAngle);
    theta = abs(theta - segmentAngle * 0.5);
    
    float currentZoom = uZoom + audioFactor + sin(t) * 0.05;
    vec2 scaledUV = vec2(cos(theta), sin(theta)) * r * currentZoom + 0.5;
    
    vec2 abOffset = vec2(uAberration + audioFactor * 0.01, 0.0);
    float rChan = IMG_NORM_PIXEL(inputImage, clamp(scaledUV + abOffset, 0.0, 1.0)).r;
    float gChan = IMG_NORM_PIXEL(inputImage, clamp(scaledUV, 0.0, 1.0)).g;
    float bChan = IMG_NORM_PIXEL(inputImage, clamp(scaledUV - abOffset, 0.0, 1.0)).b;
    
    vec3 col = vec3(rChan, gChan, bChan);
    
    gl_FragColor = vec4(col, 1.0);
}
