/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "Full-frame flowing silk and opal marble textures with two-stage domain warping.",
  "CATEGORIES": ["SilkMarble", "Background"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123);
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 4; i++) {
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    vec2 q = vec2(fbm(p + tCircle), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + uWarpDepth * q + tCircle.y), fbm(p + uWarpDepth * q + tCircle.x));
    float f = fbm(p + r);
    
    float audioVal = shapeAudio(uAudioLow);
    vec3 col = 0.5 + 0.5 * cos(TWO_PI * (vec3(0.1, 0.3, 0.6) + f * 2.0 + tCircle.x * 0.1));
    col += vec3(0.8, 0.9, 1.0) * pow(f, 3.0) * uSheen * (1.0 + audioVal);
    
    gl_FragColor = vec4(col, 1.0);
}
