/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A hyper-dense network of micro-fractures detonates outward from a localized strike, tracing branching luminous veins through glass while preserving pure obsidian negative spaces.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float voronoiEdge(vec2 p, float t) {
    vec2 n = floor(p), f = fract(p);
    float d1 = 8.0, d2 = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
            o = 0.5 + 0.42 * sin(t + 6.2831853 * o);
            float d = length(g + o - f);
            if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) { d2 = d; }
        }
    }
    return d2 - d1;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 center = vec2(0.2, -0.1);
    vec2 p = uv - center;
    float r = length(p);
    float theta = atan(p.y, p.x);
    
    vec2 warpP = vec2(theta * 1.5, log(r + 0.1) * 2.0 - t);
    float edge = voronoiEdge(warpP * uScale, t);
    
    float crack = smoothstep(uCrackWidth, 0.0, abs(edge));
    crack *= smoothstep(1.2, 0.0, r);
    
    vec3 col = vec3(0.22, 0.85, 1.0) * crack * uGlow * (1.0 + uAudioGain);
    col += vec3(1.0) * pow(crack, 3.0);
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(smoothstep(0.02, 0.08, luma) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
