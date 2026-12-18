/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "uSpecularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
}

vec3 getFacetNormal(vec2 p, float t) {
    vec2 n = floor(p);
    vec2 f = fract(p);
    float md = 8.0;
    vec2 bestCenter = vec2(0.0);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 c = vec2(float(i), float(j));
            vec2 h = hash2(n + c);
            vec2 pos = c + 0.5 + 0.4 * vec2(cos(t + h.x * 6.2831853), sin(t + h.y * 6.2831853));
            float d = length(f - pos);
            if (d < md) {
                md = d;
                bestCenter = f - pos;
            }
        }
    }
    return normalize(vec3(bestCenter, 0.4));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    vec3 lightDir = normalize(vec3(cos(t * 1.5), sin(t * 1.5), 0.6));
    
    vec3 normR = getFacetNormal(p - uv * uDispersion, t);
    vec3 normG = getFacetNormal(p, t);
    vec3 normB = getFacetNormal(p + uv * uDispersion, t);
    
    vec3 view = vec3(0.0, 0.0, 1.0);
    float specR = pow(max(dot(reflect(-lightDir, normR), view), 0.0), uSpecularPower);
    float specG = pow(max(dot(reflect(-lightDir, normG), view), 0.0), uSpecularPower);
    float specB = pow(max(dot(reflect(-lightDir, normB), view), 0.0), uSpecularPower);
    vec3 specular = vec3(specR, specG, specB) * (2.0 + high * 3.0);
    
    vec3 gemPalette = mix(vec3(0.05, 0.4, 0.8), vec3(0.6, 0.1, 0.7), sin(normG.x * 5.0 + t) * 0.5 + 0.5);
    float diff = max(dot(normG, lightDir), 0.15);
    
    vec3 col = gemPalette * diff + specular;
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    
    gl_FragColor = vec4(col, 1.0);
}
