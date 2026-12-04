/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Industrial Techno Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobeRate", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float t) {
    p.xy *= rot(p.z * twist * 0.15);
    vec3 q = p;
    q.xy = mod(q.xy + 2.0, 4.0) - 2.0;
    q.z = mod(q.z + 2.0, 4.0) - 2.0;
    
    // Keep center tunnel safe
    float safeCenter = length(p.xy) - 0.95;
    
    // Brutalist pillars & sliding gates
    float pillars = sdBox(q, vec3(0.35, 0.35, 2.0) * structureScale);
    float gates = sdBox(q - vec3(0.0, sin(t * 2.0 + p.z) * 0.5, 0.0), vec3(0.6, 0.08, 0.6) * structureScale);
    float truss = length(q.xz) - 0.05 * complexity;
    
    float d = min(pillars, min(gates, truss));
    return max(d, -safeCenter);
}

vec3 calcNormal(vec3 p, float t) {
    vec2 e = vec2(0.002, 0.0);
    return normalize(vec3(
        map(p + e.xyy, t) - map(p - e.xyy, t),
        map(p + e.yxy, t) - map(p - e.yxy, t),
        map(p + e.yyx, t) - map(p - e.yyx, t)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    vec3 ro = vec3(0.0, 0.0, t * 3.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    rd.xy *= rot(sin(t * 0.3) * 0.2);
    
    float d = 0.0;
    float tMax = 20.0;
    vec3 p;
    float hit = 0.0;
    
    for(int i = 0; i < 36; i++) {
        p = ro + rd * d;
        float h = map(p, t);
        if(abs(h) < 0.005) {
            hit = 1.0;
            break;
        }
        d += h * 0.7;
        if(d > tMax) break;
    }
    
    vec3 col = vec3(0.0);
    
    if(hit > 0.5) {
        vec3 n = calcNormal(p, t);
        vec3 lightPos = ro + vec3(sin(t * 1.5) * 1.5, cos(t * 1.5) * 1.5, 2.0);
        vec3 l = normalize(lightPos - p);
        vec3 v = normalize(-rd);
        vec3 r = reflect(-l, n);
        
        float diff = max(dot(n, l), 0.0);
        float spec = pow(max(dot(r, v), 0.0), 16.0) * specularGlow;
        float rim = pow(1.0 - max(dot(v, n), 0.0), 3.0);
        
        vec3 baseMetal = vec3(0.15, 0.17, 0.2);
        vec3 cyanAccent = hsv2rgb(vec3(0.5 + hueShift, 0.8, 0.9));
        vec3 redAccent = hsv2rgb(vec3(0.0 + hueShift, 0.9, 1.0));
        
        float gridPattern = step(0.92, sin(p.z * 10.0 * complexity)) * step(0.92, sin(p.x * 10.0 * complexity));
        vec3 accentCol = mix(cyanAccent, redAccent, step(0.0, sin(p.z * 0.5)));
        
        col = baseMetal * (diff + 0.1) + spec * vec3(0.9) + rim * accentCol + gridPattern * accentCol * 2.0;
        col *= 1.0 - (d / tMax); // Depth distance fog
    }
    
    // Laser grid effect overlay
    float laser = pow(max(0.0, sin(atan(uv.y, uv.x) * 8.0 + t * 4.0)), 20.0) * laserIntensity;
    vec3 laserCol = hsv2rgb(vec3(0.95 + hueShift, 1.0, 1.0)) * laser * step(0.2, length(uv));
    col += laserCol;
    
    // Strobe option (default 0.0)
    if(strobeRate > 0.01) {
        col *= step(0.5, fract(TIME * strobeRate * 15.0));
    }
    
    // High-contrast clean overlay alpha
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}