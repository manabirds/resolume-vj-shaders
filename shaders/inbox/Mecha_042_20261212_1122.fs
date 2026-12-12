/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "metallicSpec", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear1 = sin(a * gearTeeth + t * 2.0) * 0.03 + 0.4;
    float edge1 = smoothstep(0.01, 0.0, abs(r - gear1) - 0.02);
    
    float gear2 = sin(a * (gearTeeth * 0.5) - t * 2.0) * 0.02 + 0.25;
    float edge2 = smoothstep(0.01, 0.0, abs(r - gear2) - 0.015);
    
    vec3 lightPos = vec3(tCircle.x, tCircle.y, 1.0);
    vec3 n = normalize(vec3(uv, sqrt(max(0.0, 1.0 - r * r))));
    float diff = max(dot(n, normalize(lightPos)), 0.1);
    float spec = pow(diff, 16.0) * metallicSpec;
    
    vec3 metal = vec3(0.3, 0.35, 0.4) * diff + vec3(spec);
    vec3 glow = coreColor.rgb * (0.03 / (r + 0.02)) * coreGlow;
    
    vec3 col = metal * (edge1 + edge2) + glow;
    col *= (1.0 + audioBass * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
