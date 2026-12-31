/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-thin glowing fracture veins radiate from a single off-center impact point across pitch-black transparent glass shards as shockwave pulses flash along crisp Voronoi cell seams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    // Log-polar impact warp
    vec2 center = vec2(0.2, -0.1);
    vec2 d = uv - center;
    float r = length(d);
    float a = atan(d.y, d.x);
    vec2 p = vec2(log(r + 0.1) * 2.0, a * 1.5) + uv * uScale;
    
    vec2 n = floor(p);
    vec2 f = fract(p);
    
    float d1 = 8.0;
    float d2 = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
            o = 0.5 + 0.4 * sin(t + 6.2831 * o);
            float dist = length(g + o - f);
            if (dist < d1) {
                d2 = d1;
                d1 = dist;
            } else if (dist < d2) {
                d2 = dist;
            }
        }
    }
    
    float edge = d2 - d1;
    float shock = sin(r * 15.0 - t * 4.0) * 0.5 + 0.5;
    float crack = smoothstep(uCrackWidth + shock * 0.02, 0.0, edge);
    
    vec3 col = vec3(0.2, 0.7, 1.0) * crack * uGlow * (1.0 + uAudioGain);
    col += vec3(1.0) * smoothstep(0.01, 0.0, edge);
    col = acesApprox(col);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
