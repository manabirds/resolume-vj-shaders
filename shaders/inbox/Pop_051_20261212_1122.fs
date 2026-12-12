/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "popColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.6, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
    return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                    dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv / heartScale;
    p.y -= 0.15 + tCircle.y * 0.08;
    
    float d = sdHeart(p * 2.5);
    vec3 col = vec3(0.0);
    
    if(d < 0.0) {
        vec3 n = normalize(vec3(p, sqrt(max(0.0, 0.25 - dot(p, p)))));
        vec3 l = normalize(vec3(tCircle.x, tCircle.y + 0.5, 1.0));
        float diff = max(dot(n, l), 0.2);
        float spec = pow(max(dot(reflect(-l, n), vec3(0,0,1)), 0.0), 20.0) * glossiness;
        col = popColor.rgb * diff + vec3(spec);
    }
    
    vec2 starUV = fract(uv * 5.0 + tCircle.x) - 0.5;
    float star = 0.02 / (length(starUV.x * starUV.y) + 0.005) * sparkleDensity;
    col += vec3(1.0, 0.9, 0.4) * star * smoothstep(0.4, 0.0, d);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
