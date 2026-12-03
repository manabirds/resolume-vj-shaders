/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "gearScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float gear(vec2 p, float r1, float r2, float teeth, float angle) {
    float d = length(p);
    float a = atan(p.y, p.x) * teeth + angle;
    float t = cos(a);
    float f = mix(r1, r2, clamp(t * 1.5, 0.0, 1.0));
    return d - f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec3 col = vec3(0.0);
    
    // Center empty, framing elements
    float centerDist = length(uv);
    if (centerDist < 0.3) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }
    
    // Rotate coordinates for layers
    float a1 = t * 0.2;
    mat2 rot1 = mat2(cos(a1), -sin(a1), sin(a1), cos(a1));
    vec2 p1 = rot1 * uv;
    
    // Gear 1
    float g1 = gear(p1 * gearScale, 0.4, 0.55, complexity, t);
    float edge1 = smoothstep(0.02, 0.0, abs(g1) - 0.01);
    
    // Circuit lines / grid
    vec2 griduv = fract(uv * 4.0) - 0.5;
    float box = sdBox(griduv, vec2(0.4));
    float circuit = smoothstep(0.02, 0.0, abs(box) - 0.005);
    
    vec3 baseCol = hsv2rgb(vec3(hueShift + centerDist * 0.2, 0.8, 1.0));
    
    col += baseCol * edge1 * glowIntensity;
    col += baseCol.gbr * circuit * 0.5 * glowIntensity;
    
    // Radial turbine blades
    float ang = atan(uv.y, uv.x);
    float blades = sin(ang * 8.0 + t * 2.0);
    float bladeMask = smoothstep(0.7, 0.9, centerDist) * smoothstep(0.5, 0.4, centerDist);
    col += vec3(0.8, 0.9, 1.0) * abs(blades) * bladeMask * 0.8 * glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}