/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical crystal caustics with chromatic dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hueRotate(vec3 col, float angle) {
    float c = cos(angle), s = sin(angle);
    mat3 m = mat3(0.299,0.587,0.114, 0.299,0.587,0.114, 0.299,0.587,0.114) +
             mat3(0.701,-0.587,-0.114, -0.299,0.413,-0.114, -0.300,-0.588,0.886)*c +
             mat3(0.168,0.330,-0.497, -0.328,0.035,0.292, 1.250,-1.050,-0.203)*s;
    return clamp(m * col, 0.0, 1.0);
}

float causticsField(vec2 p, float t, float kick) {
    vec2 d = p;
    for (int i = 1; i <= 4; i++) {
        float fi = float(i);
        vec2 tc = vec2(cos(t * fi * 0.25), sin(t * fi * 0.25));
        d.x += sin(d.y * fi * 0.75 + tc.x + t) * (uWarp + kick * 0.4);
        d.y += cos(d.x * fi * 0.85 + tc.y - t) * (uWarp + kick * 0.4);
    }
    return abs(sin(d.x) * cos(d.y));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    float redField = causticsField(p * (1.0 - uDispersion), loopT, kick);
    float grnField = causticsField(p, loopT, kick);
    float bluField = causticsField(p * (1.0 + uDispersion), loopT, kick);
    
    vec3 col;
    col.r = pow(1.0 / (abs(redField) + 0.02), uGlow);
    col.g = pow(1.0 / (abs(grnField) + 0.02), uGlow);
    col.b = pow(1.0 / (abs(bluField) + 0.02), uGlow);
    
    col = col / (col + vec3(1.0)); // Filmic compression
    col *= vec3(0.7, 0.9, 1.2) + kick * 0.3;
    col = hueRotate(col, hueShift * 6.28318);
    
    gl_FragColor = vec4(col, 1.0);
}
