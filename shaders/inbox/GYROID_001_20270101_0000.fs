/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A triply periodic minimal-surface gyroid shell glows intensely along its thin internal lattice boundaries while keeping the background dark.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 }, { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
float gyroidField(vec3 p, float scale) {
    vec3 q = p * scale;
    return abs(dot(sin(q), cos(q.zxy)));
}

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 ro = vec3(sin(t), cos(t), -2.5);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float acc = 0.0;
    for (int i = 0; i < 48; i++) {
        vec3 p = ro + rd * d;
        float g = gyroidField(p, uScale);
        float dist = abs(g - 0.5) - uThickness;
        if (dist < 0.005) {
            acc += (1.0 - float(i) / 48.0);
        }
        d += max(abs(dist), 0.02);
        if (d > 5.0) break;
    }
    
    vec3 col = vec3(0.0, uGlow, uGlow * 1.5) * acc * 0.15;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
