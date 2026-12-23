/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "Resolume FF_EFFECT video filter with RGB chromatic aberration and kaleidoscopic fold.",
  "CATEGORIES": ["Effect", "Filter"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centeredUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(centeredUV);
    float theta = atan(centeredUV.y, centeredUV.x);
    
    float segAngle = TWO_PI / uSegments;
    theta = mod(theta, segAngle);
    theta = abs(theta - segAngle * 0.5);
    
    vec2 foldedUV = vec2(cos(theta), sin(theta)) * r + 0.5;
    float audioVal = shapeAudio(uAudioBass);
    
    float ab = uAberration * (1.0 + audioVal * 2.0);
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(foldedUV + vec2(ab, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(foldedUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(foldedUV - vec2(ab, 0.0), 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
