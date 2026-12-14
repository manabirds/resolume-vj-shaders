/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.6, 1.0, 1.0] } ] }*/
vec2 hash22(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(vec2(p.x * p.y, (p.x + p.y) * p.x));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    float ca = cos(t * 0.25);
    float sa = sin(t * 0.25);
    mat2 rot = mat2(ca, -sa, sa, ca);
    uv = rot * uv;
    
    vec2 st = uv * facetScale;
    vec2 g = floor(st);
    vec2 f = fract(st);
    
    vec2 p = hash22(g);
    vec2 point = 0.5 + 0.4 * sin(t + 6.2831 * p);
    vec2 diff = point - f;
    float d = length(diff);
    
    float v = 0.0;
    vec2 closestN = vec2(0.0);
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 np = hash22(g + neighbor);
            vec2 npoint = neighbor + 0.5 + 0.4 * sin(t + 6.2831 * np);
            vec2 ndiff = npoint - f;
            float nd = length(ndiff);
            if(nd < d) {
                d = nd;
                closestN = ndiff;
            }
        }
    }
    
    vec3 col = vec3(0.0);
    float edge = smoothstep(0.0, 0.08 + roughness * 0.1, d);
    
    float rOffset = dispersion * 0.05;
    float gOffset = 0.0;
    float bOffset = -dispersion * 0.05;
    
    vec3 gemTint = primaryColor.rgb;
    float rChannel = smoothstep(0.2, 0.0, length(closestN + vec2(rOffset)));
    float gChannel = smoothstep(0.2, 0.0, length(closestN + vec2(gOffset)));
    float bChannel = smoothstep(0.2, 0.0, length(closestN + vec2(bOffset)));
    
    col = vec3(rChannel, gChannel, bChannel) * gemTint;
    col += vec3(0.8, 0.9, 1.0) * (1.0 - edge) * 0.7;
    
    float spec = pow(max(1.0 - d * 2.5, 0.0), 4.0);
    col += vec3(1.0) * spec * glowIntensity;
    
    col += vec3(0.02, 0.05, 0.1) * (1.0 - length(uv) * 0.8);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
