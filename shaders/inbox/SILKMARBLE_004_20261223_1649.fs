/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Two-stage domain warping silk and opal marble flow with audio-reactive sheen.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.5, 6.2831853);
    vec2 tCircle = vec2(cos(t), sin(t)) * 0.5;
    
    vec2 q = vec2(fbm(uv + tCircle), fbm(uv + vec2(5.2, 1.3)));
    vec2 r = vec2(fbm(uv + uWarpDepth * q + tCircle * 0.5), fbm(uv + q + vec2(1.7, 9.2)));
    float f = fbm(uv + r);
    
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.5;
    
    vec3 col = mix(
        vec3(0.05, 0.02, 0.15),
        vec3(0.1, 0.5, 0.8),
        clamp(f * f * 4.0, 0.0, 1.0)
    );
    col = mix(col, vec3(0.9, 0.7, 1.0), clamp(length(q), 0.0, 1.0));
    col += vec3(0.2, 0.8, 0.9) * (r.x * uSheen + audioP);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
