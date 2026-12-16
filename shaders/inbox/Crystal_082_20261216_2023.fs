/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic crystal facet refraction and caustics loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemTone", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < md) {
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
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    vec2 rotUv = vec2(uv.x * cos(t * 0.2) - uv.y * sin(t * 0.2), uv.x * sin(t * 0.2) + uv.y * cos(t * 0.2));
    
    vec3 v = voronoiFacets(rotUv * facetScale, t);
    vec2 grad = v.yz / (v.x + 0.001);
    vec3 normal = normalize(vec3(-grad, 1.2));
    
    vec3 lightPos = vec3(sin(t * 2.0) * 0.8, cos(t * 2.0) * 0.8, 1.5);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    
    float spec = pow(max(dot(reflect(-lightDir, normal), viewDir), 0.0), 32.0) * specularBoost;
    float edge = 1.0 - smoothstep(0.0, 0.15, v.x);
    
    vec3 col = vec3(0.0);
    float disp = dispersion * 0.15 * (1.0 + audioHigh * 0.5);
    for(int i = 0; i < 3; i++) {
        float shift = float(i - 1) * disp;
        vec3 vSplit = voronoiFacets((rotUv + normal.xy * shift) * facetScale, t);
        float facetId = sin(vSplit.x * 12.0 + float(i) * 2.1 + t);
        col[i] = 0.3 + 0.7 * abs(facetId);
    }
    
    col *= gemTone.rgb * (1.0 + audioBass * 0.4);
    col += vec3(spec) * (1.0 + edge * 2.0);
    col += edge * gemTone.rgb * 0.8;
    
    // chromatic rainbow caustics
    vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (v.x * 2.0 + hueShift + vec3(0.0, 0.33, 0.67)));
    col = mix(col, rainbow * (col + 0.3), 0.35);
    col *= glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
