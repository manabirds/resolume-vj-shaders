/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Heavy brutalist industrial metal gates feature brushed-metal normal maps, orbiting point light highlights, and sharp neon safety edges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDepth",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    }
  ]
}*/
float boxSDF(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioKick = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  if (length(uv) < 1.4) {
    vec3 ro = vec3(0.0, 0.0, -4.0 + audioKick * 0.3);
    vec3 rd = normalize(vec3(uv, 1.5));
    
    float d = 0.0;
    float dist = 0.0;
    for (int i = 0; i < 35; i++) {
      vec3 p = ro + rd * dist;
      p.xy *= mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
      float box1 = boxSDF(p, vec3(1.2, 1.2, 0.3));
      float box2 = boxSDF(p, vec3(0.9, 0.9, 0.5));
      d = max(-box2, box1);
      if (d < 0.001 || dist > 10.0) break;
      dist += d;
    }
    
    if (dist < 10.0) {
      vec3 p = ro + rd * dist;
      vec3 lightPos = vec3(sin(t) * 3.0, cos(t) * 3.0, -2.0);
      vec3 lDir = normalize(lightPos - p);
      vec3 n = normalize(p);
      float diff = max(dot(n, lDir), 0.0);
      float spec = pow(max(dot(reflect(-lDir, n), -rd), 0.0), 16.0 * uRoughness);
      
      vec3 metalCol = vec3(0.18, 0.2, 0.22);
      col = metalCol * (diff + 0.1) + vec3(1.0, 0.3, 0.1) * spec * uGlow;
      
      float edge = smoothstep(0.0, 0.05, abs(p.x - p.y));
      col += vec3(0.0, 0.8, 1.0) * (1.0 - edge) * 0.5;
    }
  }
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
