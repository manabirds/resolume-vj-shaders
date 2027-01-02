/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["EFFECT"],
  "DESCRIPTION": "Live video input is processed through bold chromatic separation splits, kaleidoscope mirrors, and musical beats.",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.0, "MAX": 0.05 },
    { "NAME": "uKaleido", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 shapeAudio(vec3 a) { return a; }

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centered = uv - 0.5;
    float r = length(centered);
    float theta = atan(centered.y, centered.x);
    
    float segment = TWO_PI / uKaleido;
    theta = mod(theta, segment);
    theta = abs(theta - segment * 0.5);
    
    vec2 kaleidoUV = vec2(cos(theta), sin(theta)) * r + 0.5;
    
    float t = mod(TIME * uSpeed, 8.0);
    float zoom = uZoom + uAudioBass * 0.1 * sin(t * TWO_PI);
    vec2 finalUV = (kaleidoUV - 0.5) / zoom + 0.5;
    
    vec4 col;
    col.r = IMG_NORM_PIXEL(inputImage, clamp(finalUV + vec2(uSplit, 0.0), 0.0, 1.0)).r;
    col.g = IMG_NORM_PIXEL(inputImage, clamp(finalUV, 0.0, 1.0)).g;
    col.b = IMG_NORM_PIXEL(inputImage, clamp(finalUV - vec2(uSplit, 0.0), 0.0, 1.0)).b;
    col.a = 1.0;
    
    gl_FragColor = col;
}
