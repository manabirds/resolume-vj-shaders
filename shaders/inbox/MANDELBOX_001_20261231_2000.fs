/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A lightweight SDF raymarched Mandelbox KIFS fractal interior invites viewers into an endless folding geometric sanctuary with orbit traps.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
} 

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 ro = vec3(sin(t * 0.5) * 0.5, cos(t * 0.3) * 0.5, t);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float minR = 10.0;
    for (int i = 0; i < 42; i++) {
        vec3 p = ro + rd * d;
        vec3 z = p;
        float dr = 1.0;
        for (int j = 0; j < 5; j++) {
            z = clamp(z, -1.0, 1.0) * 2.0 - z;
            float m2 = dot(z, z);
            minR = min(minR, m2);
            if (m2 < 0.5) {
                z *= 4.0;
                dr *= 4.0;
            } else if (m2 < 1.0) {
                float f = 1.0 / m2;
                z *= f;
                dr *= f;
            }
            z = z * uScale + p;
            dr = dr * abs(uScale) + 1.0;
        }
        float dist = (length(z) - 1.5) / abs(dr);
        d += dist * 0.72;
        if (dist < 0.001 || d > 20.0) break;
    }
    
    vec3 col = vec3(0.0);
    col += mix(vec3(0.0, 0.4, 0.8), vec3(0.8, 0.1, 0.9), minR * uOrbitTint);
    col *= (1.0 / (d * 0.2 + 1.0)) * uGlow;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
