/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy industrial brutalist sliding metal gates with laser accents",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 6.0, "MAX": 48.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    // Sliding monolithic gates
    float slide = sin(t * 2.0) * 0.18;
    vec2 uvLeft = uv + vec2(slide + 0.45, 0.0);
    vec2 uvRight = uv - vec2(slide + 0.45, 0.0);
    
    float b1 = boxSDF(uvLeft, vec2(gateWidth, 0.7));
    float b2 = boxSDF(uvRight, vec2(gateWidth, 0.7));
    float gates = min(b1, b2);
    
    // 2.5D brushed metal normal
    vec2 eps = vec2(0.003, 0.0);
    float nx = (min(boxSDF(uvLeft + eps.xy, vec2(gateWidth, 0.7)), boxSDF(uvRight + eps.xy, vec2(gateWidth, 0.7))) -
                min(boxSDF(uvLeft - eps.xy, vec2(gateWidth, 0.7)), boxSDF(uvRight - eps.xy, vec2(gateWidth, 0.7)))) / (2.0 * eps.x);
    float ny = (min(boxSDF(uvLeft + eps.yx, vec2(gateWidth, 0.7)), boxSDF(uvRight + eps.yx, vec2(gateWidth, 0.7))) -
                min(boxSDF(uvLeft - eps.yx, vec2(gateWidth, 0.7)), boxSDF(uvRight - eps.yx, vec2(gateWidth, 0.7)))) / (2.0 * eps.x);
    vec3 normal = normalize(vec3(-nx, -ny, 0.35));
    
    vec3 lightDir = normalize(vec3(0.5, 0.8, 1.2));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), metallicRoughness);
    
    float gateMask = smoothstep(0.005, 0.0, gates);
    vec3 steel = (diff * vec3(0.35, 0.38, 0.42) + spec * vec3(0.9, 0.95, 1.0)) * gateMask;
    
    // Central high-energy laser beam
    float beam = 0.008 / (abs(uv.x) + 0.01) * (1.0 + audioBass * 0.6);
    float hBeams = 0.004 / (abs(sin(uv.y * 12.0 + t * 4.0)) * 0.2 + 0.01);
    
    vec3 col = steel;
    col += (beam + hBeams * 0.3) * accentColor.rgb * laserGlow;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
