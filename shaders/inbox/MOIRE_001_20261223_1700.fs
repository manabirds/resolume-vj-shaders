/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast Moire interference pattern on pure black background.",
  "CATEGORIES": ["Moire", "Overlay"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audioVal = shapeAudio(uAudioFFT);
    float r = length(uv);
    
    float wave1 = sin((r - tCircle.x * 0.1) * uDensity * TWO_PI);
    
    float c = cos(tCircle.y * 0.5);
    float s = sin(tCircle.y * 0.5);
    mat2 rot = mat2(c, -s, s, c);
    vec2 rotUV = rot * uv;
    float wave2 = sin((rotUV.x + uOffset) * uDensity * TWO_PI);
    
    float interference = abs(wave1 * wave2);
    float pattern = exp(-interference * uSharpness * (1.0 + audioVal));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * pattern;
    col += vec3(0.9, 0.2, 1.0) * pow(pattern, 2.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
