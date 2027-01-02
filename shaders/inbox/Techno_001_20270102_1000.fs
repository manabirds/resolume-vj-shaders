/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Towering brushed-metal brutalist monolith gates recoil hydraulically around an open central flight corridor while an orbiting point light carves blinding specular edges and sharp neon rims against deep darkness.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.785398, 6.2831853);
    
    vec2 p = uv * uScale;
    float box = max(abs(p.x) - 0.8, abs(p.y) - 1.2);
    float innerHole = max(abs(p.x) - 0.35, abs(p.y) - 0.9);
    float shape = max(box, -innerHole);
    
    float d = abs(shape);
    float aa = fwidth(d);
    float rim = 1.0 - smoothstep(0.0, max(aa * 2.0, 0.04), d);
    
    vec3 col = vec3(0.0);
    if (shape < 0.0 && abs(p.x) > 0.35) {
        col = vec3(0.18, 0.2, 0.25) * (1.0 - abs(p.y) * 0.2);
        col += vec3(0.0, 0.85, 0.95) * rim * (1.0 + shapeAudio(uAudioLow) * 2.0);
    }
    
    col = acesApprox(col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
