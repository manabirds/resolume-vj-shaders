/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A lightweight raymarched Mandelbox KIFS fractal interior glows with orbit-trapped neon structures and metallic facets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void sphereFold(inout vec3 z, inout float dz) {
    float r2 = dot(z, z);
    if (r2 < 0.5) {
        float temp = 2.0;
        z *= temp;
        dz *= temp;
    } else if (r2 < 1.0) {
        float temp = 1.0 / r2;
        z *= temp;
        dz *= temp;
    }
}

void boxFold(inout vec3 z) {
    z = clamp(z, -1.0, 1.0) * 2.0 - z;
}

float mandelboxSdf(vec3 p, float scale) {
    vec3 z = p;
    float dz = 1.0;
    for (int i = 0; i < 5; i++) {
        boxFold(z);
        sphereFold(z, dz);
        z = z * scale + p;
        dz = dz * abs(scale) + 1.0;
    }
    return (length(z) - 1.5) / abs(dz);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 ro = vec3(sin(t * 0.5) * 0.5, cos(t * 0.3) * 0.5, t);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float minR = 1e5;
    for (int i = 0; i < 42; i++) {
        vec3 p = ro + rd * d;
        float ds = mandelboxSdf(p, uScale);
        minR = min(minR, length(p));
        if (ds < 0.001 || d > 10.0) break;
        d += ds * 0.72;
    }
    
    vec3 col = vec3(0.1, 0.4, 0.8) * (1.0 / (d * d * 0.5 + 1.0)) * uGlow;
    col += vec3(0.9, 0.2, 0.7) * (1.0 / (minR + 0.5)) * uOrbitTint;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
