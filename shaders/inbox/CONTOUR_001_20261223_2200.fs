/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Topographic Contour Overlay", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash5(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise5(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash5(i + vec2(0.0, 0.0)), hash5(i + vec2(1.0, 0.0)), u.x),
               mix(hash5(i + vec2(0.0, 1.0)), hash5(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm5(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 3; i++) {
        v += a * noise5(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv.y += uTilt;
    vec2 p = uv * uScale + tCircle * 0.2;
    float h = fbm5(p);
    
    float c = abs(fract(h * uLevels) - 0.5) / max(fwidth(h * uLevels), 0.0001);
    float line = clamp(1.0 - c * 0.5, 0.0, 1.0);
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), h) * line * (1.0 + audioBoost);
    
    float luma = dot(col, vec2(0.299, 0.587).xyx);
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
