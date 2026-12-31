/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A triply periodic gyroid minimal-surface shell glows along its thin internal lattice boundaries.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 }, { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
const float TWO_PI = 6.2831853;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft) { return pow(clamp(rawFft, 0.0, 1.0), 2.5); }

float gyroidField(vec3 p, float scale) {
    vec3 q = p * scale;
    return abs(dot(sin(q), cos(q.zxy))) - 0.1;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float bass = shapedFft(audioBass);
    
    vec3 rayOri = vec3(0.0, 0.0, -3.0);
    vec3 rayDir = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float gyroidVal = 0.0;
    for (int i = 0; i < 48; i++) {
        vec3 p = rayOri + rayDir * d;
        p.xy *= mat2(cos(t), -sin(t), sin(t), cos(t));
        float g = gyroidField(p, uScale);
        if (abs(g) < 0.005 || d > 6.0) break;
        d += g * 0.5;
    }
    
    vec3 col = vec3(0.0);
    if (d < 6.0) {
        vec3 p = rayOri + rayDir * d;
        float rim = 1.0 - clamp(d / 6.0, 0.0, 1.0);
        vec3 crystalBlue = vec3(0.1, 0.8, 1.0);
        vec3 deepPurple = vec3(0.5, 0.1, 0.8);
        col = mix(deepPurple, crystalBlue, rim) * rim * (1.0 + bass * uAudioGain) * uGlow;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
