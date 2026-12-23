/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Glossy liquid chrome metaballs with analytical normals and neon rim light", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audio = shapeAudio(uAudioLow);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uBlobCount) {
            float fi = float(i);
            vec2 center = vec2(sin(t * (0.5 + fi * 0.15) + fi * 1.2), cos(t * (0.4 - fi * 0.1) + fi * 0.8)) * 0.4;
            vec2 d = uv - center;
            float r2 = dot(d, d);
            float eps = 0.001 + uSmoothness * 0.1;
            float val = 0.05 / (r2 + eps);
            phi += val;
            grad += -2.0 * val * d / (r2 + eps);
        }
    }
    
    float threshold = 1.5 - audio * 0.3;
    float mask = smoothstep(threshold - 0.1, threshold + 0.1, phi);
    
    vec2 n2 = normalize(grad + 1e-5);
    vec3 N = normalize(vec3(n2, 0.5));
    vec3 I = vec3(0.0, 0.0, -1.0);
    vec3 R = reflect(I, N);
    
    vec3 col = vec3(0.1, 0.2, 0.4) + 0.5 * cos(R.xyx * 3.14159 + vec3(0.0, 2.0, 4.0));
    col *= uChromeContrast;
    col += vec3(0.0, 0.8, 1.0) * pow(max(0.0, 1.0 - abs(N.z)), 2.0) * (1.0 + audio);
    
    col *= mask;
    gl_FragColor = vec4(col, 1.0);
}
