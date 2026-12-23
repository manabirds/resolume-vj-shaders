/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "Vibrant full-frame abstract neon plasma vortex and flowing iridescent liquid ribbons.",
  "CATEGORIES": ["Abstract", "Background"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
    
    vec2 p = uv * uScale;
    float audioVal = shapeAudio(uAudioBass);
    
    for (int i = 1; i < 4; i++) {
        float fi = float(i);
        p.x += sin(p.y + tCircle.x * fi + audioVal) / fi;
        p.y += cos(p.x + tCircle.y * fi) / fi;
    }
    
    vec3 col = 0.5 + 0.5 * cos(TWO_PI * (vec3(0.0, 0.33, 0.67) + length(p) + tCircle.x * 0.1));
    col *= (1.0 + audioVal * 0.8);
    
    gl_FragColor = vec4(col, 1.0);
}
