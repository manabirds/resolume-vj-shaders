/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Metal Industrial Portal [Layer 4]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uBevel", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.5 },
    { "NAME": "uLaserIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.7, 0.75, 0.8, 1.0] }
  ]
}*/
const float PI = 3.14159265359;

mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

float boxSDF(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
    // Ensure camera ray path length(p.xy) < 1.0 is preserved or outside
    vec3 pMod = p;
    pMod.z = mod(p.z + t * 4.0, 6.0) - 3.0;
    
    // Interlocking sliding monolith slabs
    float slide = sin(floor((p.z + t * 4.0) / 6.0) + t) * 0.8;
    vec3 pLeft = pMod - vec3(-1.8 + slide, 0.0, 0.0);
    vec3 pRight = pMod - vec3(1.8 - slide, 0.0, 0.0);
    
    float d1 = boxSDF(pLeft, vec3(1.0, 2.5, 1.8));
    float d2 = boxSDF(pRight, vec3(1.0, 2.5, 1.8));
    
    // Top crossbeam truss
    vec3 pTop = pMod - vec3(0.0, 2.2, 0.0);
    float d3 = boxSDF(pTop, vec3(3.2, 0.5, 1.2));
    
    return min(min(d1, d2), d3) - uBevel * 0.2;
}

vec3 calcNormal(vec3 p, float t) {
    vec2 e = vec2(0.003, -0.003);
    return normalize(e.xyy * map(p + e.xyy, t) + e.yyx * map(p + e.yyx, t) +
                     e.yxy * map(p + e.yxy, t) + e.xxx * map(p + e.xxx, t));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 ro = vec3(0.0, 0.0, -5.0);
    vec3 rd = normalize(vec3(uv, 1.5));
    rd.xy = rot(sin(t * 0.5) * 0.08) * rd.xy;
    
    float dTotal = 0.0;
    vec3 p = ro;
    float hit = 0.0;
    
    // <= 36 steps safe raymarching
    for (int i = 0; i < 36; i++) {
        p = ro + rd * dTotal;
        float d = map(p, t);
        if (d < 0.004) {
            hit = 1.0;
            break;
        }
        dTotal += d;
        if (dTotal > 20.0) break;
    }
    
    vec3 col = vec3(0.015, 0.02, 0.025);
    if (hit > 0.5) {
        vec3 n = calcNormal(p, t);
        vec3 lightPos = vec3(cos(t) * 2.5, sin(t) * 2.5, p.z - 2.0);
        vec3 lDir = normalize(lightPos - p);
        
        float diff = max(dot(n, lDir), 0.0);
        float spec = pow(max(dot(reflect(-lDir, n), -rd), 0.0), 32.0);
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        
        // Industrial brushed surface banding
        float striation = sin(p.y * 40.0) * cos(p.x * 40.0) * 0.05;
        
        vec3 base = metalColor.rgb * (diff * 0.8 + 0.15 + striation);
        vec3 rimCol = accentColor.rgb * rim * uLaserIntensity;
        vec3 specCol = vec3(1.0) * spec * 1.5;
        
        col = base + rimCol + specCol;
        col *= exp(-0.06 * dTotal);
    }
    
    // Laser seam at monolith intersection
    float seam = 0.003 / (abs(uv.x) + 0.003);
    col += accentColor.rgb * seam * 0.25 * uLaserIntensity;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
