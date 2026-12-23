/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments.",
  "CATEGORIES": ["Chladni", "Overlay"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audioVal = shapeAudio(uAudioSub);
    float n = uModeN + floor(audioVal * 2.0);
    float m = uModeM;
    
    float x = uv.x;
    float y = uv.y;
    float f = cos(n * PI * x) * cos(m * PI * y) - cos(m * PI * x) * cos(n * PI * y) + tCircle.x * 0.1;
    
    float line = smoothstep(uLineWidth, 0.0, abs(f));
    
    vec3 col = vec3(0.0, 0.9, 1.0) * line;
    col += vec3(0.9, 0.3, 1.0) * line * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
