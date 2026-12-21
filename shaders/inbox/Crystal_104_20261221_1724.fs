/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4] Prismatic Crystal & Diamond Facet VJ visual",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(t + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(sqrt(md), mr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float audio = shapeAudio(uAudioHigh);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 v = voronoi(uv * uScale, t);
    vec2 N = normalize(v.yz + 0.001);
    
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.5));
    float spec = pow(max(dot(reflect(vec3(0,0,-1), vec3(N, 0.5)), lightDir), 0.0), 32.0);
    
    vec3 col;
    col.r = sin(v.x * 10.0 + t + uDispersion) * 0.5 + 0.5;
    col.g = sin(v.x * 10.0 + t) * 0.5 + 0.5;
    col.b = sin(v.x * 10.0 + t - uDispersion) * 0.5 + 0.5;
    
    col = col * 0.6 + vec3(spec * 1.5) + vec3(audio);
    gl_FragColor = vec4(col, 1.0);
}
