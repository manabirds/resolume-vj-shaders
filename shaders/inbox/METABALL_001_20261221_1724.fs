/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4] Liquid chrome metaballs with analytical normals",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 palette(float t) {
    return vec3(0.5) + vec3(0.5) * cos(6.28318 * (vec3(1.0) * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float audio = shapeAudio(uAudioLow);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int maxBlobs = int(uBlobCount + 0.5);
    
    for (int i = 0; i < 10; i++) {
        if (i >= maxBlobs) break;
        float fi = float(i);
        vec2 pos = vec2(cos(t * 0.7 + fi * 1.3), sin(t * 0.9 + fi * 1.7)) * 0.45;
        vec2 d = uv - pos;
        float d2 = dot(d, d) + 0.001;
        float radius = (0.04 + audio * 0.03);
        float field = radius / d2;
        phi += field;
        grad -= 2.0 * d * radius / (d2 * d2);
    }
    
    vec3 col = vec3(0.02);
    float iso = uSmoothness * 10.0;
    if (phi > iso) {
        vec3 N = normalize(vec3(grad, 1.0));
        vec3 I = vec3(0.0, 0.0, -1.0);
        vec3 R = reflect(I, N);
        float spec = pow(max(R.z, 0.0), 16.0);
        float rim = pow(1.0 - max(dot(-I, N), 0.0), 3.0);
        vec3 baseCol = palette(R.x * 0.5 + R.y * 0.5 + t * 0.1);
        col = pow(baseCol, vec3(uChromeContrast)) + vec3(spec) + vec3(0.0, 0.8, 1.0) * rim * (1.0 + audio * 2.0);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
