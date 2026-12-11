/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "itemScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.1, 0.9, 0.9, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float heartSDF(vec2 p) {
    p.y -= 0.1;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * sign(p.x - p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv * (2.0 / itemScale);
    float pulse = 1.0 + 0.15 * sin(t * 2.0) * (1.0 + audioBass);
    p *= pulse;
    
    float hDist = heartSDF(p);
    vec3 col = vec3(0.05, 0.02, 0.08);
    
    if (hDist < 0.0) {
        float gloss = pow(clamp(1.0 - abs(hDist) * 4.0, 0.0, 1.0), 2.0) * specularGloss;
        vec3 base = primaryColor.rgb;
        col = base * (0.6 + 0.4 * sin(t + p.x)) + vec3(gloss);
    } else if (hDist < 0.05) {
        col = accentColor.rgb;
    }
    
    vec2 sp = uv * 4.0;
    sp.x += sin(t + sp.y) * 0.2;
    float sparkle = pow(max(0.0, 1.0 - length(fract(sp) - 0.5) * 3.0), 4.0);
    col += accentColor.rgb * sparkle * (0.5 + 0.5 * sin(t * 4.0));
    
    col *= (1.0 + audioBass * 0.3);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
