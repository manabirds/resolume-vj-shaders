/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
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

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float normTime = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCirc = vec2(cos(normTime), sin(normTime));
    
    float ang = rotationSpeed * normTime;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    vec2 p = rot * uv * facetScale;
    
    float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0) * audioBass * 0.3;
    p += tCirc * 0.5;
    
    vec3 rgbCol = vec3(0.0);
    vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 1.0 + pulse));
    
    for (int i = 0; i < 3; i++) {
        float shift = float(i - 1) * dispersion;
        vec3 v = voronoiFacets(p + shift, normTime * 0.5);
        vec3 normal = normalize(vec3(v.yz, 0.2 + v.x));
        float diff = max(dot(normal, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
        float edge = smoothstep(0.0, 0.1, v.x);
        
        float channelHue = fract(hueShift + float(i) * 0.08 + v.x * 0.2);
        vec3 gemColor = hsv2rgb(vec3(channelHue, 0.8, 0.9));
        
        vec3 layerColor = gemColor * (diff * 0.7 + spec * 1.5) * edge;
        if (i == 0) rgbCol.r = layerColor.r;
        if (i == 1) rgbCol.g = layerColor.g;
        if (i == 2) rgbCol.b = layerColor.b;
    }
    
    rgbCol += vec3(causticGlow * pow(rgbCol.r + rgbCol.g + rgbCol.b, 2.0));
    gl_FragColor = vec4(rgbCol, 1.0);
}
