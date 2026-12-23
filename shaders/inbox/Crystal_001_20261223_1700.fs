/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dazzling Prismatic Crystal Facets", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec2 hash22(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(vec2(p.x * p.y, (p.x + p.y) * p.x));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
    
    vec2 st = uv * uScale;
    vec2 i = floor(st);
    vec2 f = fract(st);
    
    float m = 8.0;
    vec2 r_point = vec2(0.0);
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 g = vec2(float(x), float(y));
            vec2 o = hash22(i + g);
            o = 0.5 + 0.5 * sin(t + 6.2831853 * o);
            vec2 diff = g + o - f;
            float d = dot(diff, diff);
            if (d < m) {
                m = d;
                r_point = diff;
            }
        }
    }
    
    float facet = sin(r_point.x * 10.0 + r_point.y * 10.0 + t) * 0.5 + 0.5;
    facet += audioMod * 0.5;
    
    vec3 col = vec3(0.0);
    col.r += sin(facet * 6.2831853 - uDispersion) * 0.5 + 0.5;
    col.g += sin(facet * 6.2831853) * 0.5 + 0.5;
    col.b += sin(facet * 6.2831853 + uDispersion) * 0.5 + 0.5;
    
    col *= smoothstep(0.8, 0.1, sqrt(m)) * (1.5 - length(uv));
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
