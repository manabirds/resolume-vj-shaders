/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] An infinite hyperbolic tiling folds recursively inward toward the boundary of a glowing circular disc.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
vec2 invertCircle(vec2 p, vec2 center, float radius) { vec2 d = p - center; float r2 = max(dot(d, d), 1e-5); return center + d * (radius * radius / r2); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    vec2 p = uv;
    int count = 0;
    
    for (int i = 0; i < 8; i++) {
        if (length(p) > 0.95) break;
        p = invertCircle(p, vec2(sin(t)*0.2, cos(t)*0.2), 0.7);
        count++;
    }
    
    float pattern = sin(p.x * 10.0) * cos(p.y * 10.0);
    vec3 col = vec3(0.5 + 0.5 * sin(float(count) * uHueStep + vec3(0.0, 2.0, 4.0)));
    col *= abs(pattern) * uGlow;
    
    float rim = smoothstep(0.9, 0.98, r);
    col += vec3(1.0, 0.8, 0.3) * rim * 2.0;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
