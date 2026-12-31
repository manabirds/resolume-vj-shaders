/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Flowing silk and opal marble textures shift smoothly with two-stage domain warping, creating pearlescent fluid striations.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 3; i++) {
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tVec = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    vec2 q = vec2(fbm(p), fbm(p + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(p + uWarpDepth * q + tVec), fbm(p + uWarpDepth * q - tVec));
    float f = fbm(p + r);
    
    vec3 col = vec3(0.1, 0.05, 0.25) + vec3(0.2, 0.5, 0.8) * f;
    col += vec3(0.8, 0.4, 0.6) * length(q) * 0.5;
    col += vec3(1.0, 1.0, 1.0) * pow(f, 3.0) * uSheen;
    
    float audioShp = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + 0.6 * audioShp);
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
