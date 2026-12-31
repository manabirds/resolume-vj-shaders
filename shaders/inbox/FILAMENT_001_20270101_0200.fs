/*{ "ISFVSN": "2.0", "DESCRIPTION": "Branching electric arc veins pulse with high-voltage luminous current.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 3; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a = mod(a, 6.2831853 / uSymmetry);
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    p += vec2(sin(t), cos(t)) * 0.5;
    
    float n = fbm(p + vec2(t * 0.5));
    float vein = 1.0 - abs(n * 2.0 - 1.0);
    vein = pow(vein, uTightness);
    
    vec3 col = vec3(0.0);
    vec3 cCyan = vec3(0.1, 0.8, 1.0);
    vec3 cWhite = vec3(1.0);
    
    col += cCyan * vein * (1.0 + high * 3.0);
    col += cWhite * pow(vein, 2.0);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
