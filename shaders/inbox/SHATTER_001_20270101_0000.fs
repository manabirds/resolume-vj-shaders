/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial impact-glass fracture veins tear across the frame, glowing along jagged Voronoi cell boundaries while shards remain dark.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec2 voronoiHash(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioVal = 0.22 + 0.14 * sin(t * 3.0);
    float shock = pow(clamp(audioVal, 0.0, 1.0), 2.5) * uAudioGain;
    
    vec2 p = uv * uScale;
    vec2 n = floor(p), f = fract(p);
    float d1 = 8.0, d2 = 8.0;
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = voronoiHash(n + g);
            o = 0.5 + 0.5 * sin(t + 6.28318 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < d1) {
                d2 = d1;
                d1 = d;
            } else if (d < d2) {
                d2 = d;
            }
        }
    }
    
    float edge = sqrt(d2) - sqrt(d1);
    float crack = smoothstep(uCrackWidth + shock * 0.02, 0.0, edge);
    
    vec3 col = vec3(0.2, 0.75, 0.95) * crack * uGlow;
    col += vec3(1.0, 1.0, 1.0) * smoothstep(uCrackWidth * 0.4, 0.0, edge);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
