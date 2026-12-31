/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Branching plasma filaments and electric arc discharge veins crackle outward from a central node in a web of high-voltage energy.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float ridgedFbm(vec2 p, float t) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 4; i++) {
        p += vec2(sin(t + float(i)), cos(t - float(i)));
        f += w * (1.0 - abs(noise(p) * 2.0 - 1.0));
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float angStep = 6.2831853 / uSymmetry;
    a = mod(a, angStep) - angStep * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    float rf = ridgedFbm(p, t);
    float arc = pow(clamp(rf, 0.0, 1.0), uTightness);
    
    float audioShp = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.4, 0.8, 1.0) * arc * (1.5 + 2.0 * audioShp);
    col += vec3(0.8, 0.2, 0.9) * arc * arc;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
